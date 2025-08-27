using Jahesh.SmartWallet.Domain.Contracts;
using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace Jahesh.SmartWallet.Persistence.PipelineBehaviors;

public class DbContextBehavior<TMessage, TResponse>
    (IHttpContextAccessor contextAccessor,
        ILogger<DbContextBehavior<TMessage, TResponse>> logger,
        SmartWalletDbContext dbContext,
        IDomainEventDispatcher domainEventDispatcher) :
    IPipelineBehavior<TMessage, TResponse> where TMessage : IMessage
{
    public async ValueTask<TResponse> Handle(TMessage message,
        CancellationToken cancellationToken,
        MessageHandlerDelegate<TMessage, TResponse> next)
    {
        IDbContextTransaction? transaction;
        var request = contextAccessor.HttpContext.Request;
        var isReadOnly = request.Method == HttpMethods.Get;

        if (isReadOnly || dbContext.HasActiveTransaction)
        {
            var response = await next(message, cancellationToken);
            return response;
        }

        var strategy = dbContext.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
          {
              transaction = await dbContext.BeginTransactionAsync(cancellationToken);

              try
              {
                  var response = await next(message, cancellationToken); // اجرای action، اما هنوز commit یا response نشده

                  while (true)
                  {
                      var events = dbContext.GetUncommitedEvents();
                      if (!events.Any()) break;

                      foreach (var domainEvent in events)
                      {
                          await domainEventDispatcher.DispatchAsync(domainEvent);
                      }
                  }

                  await dbContext.CommitTransactionAsync(transaction, cancellationToken);
                  return response;
              }
              catch (Exception ex)
              {
                  logger?.LogError(ex, "Exception during action. Transaction rolled back.");
                  throw;
              }
          });
    }

}