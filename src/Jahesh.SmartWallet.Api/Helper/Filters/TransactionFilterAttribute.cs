using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Domain.Contracts;
using Jahesh.SmartWallet.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Jahesh.SmartWallet.Api.Helper.Filters
{
    /// <summary>
    ///
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="dbContext"></param>
    /// <param name="domainEventDispatcher"></param>
    public class TransactionFilterAttribute(ILogger<TransactionFilterAttribute> logger, SmartWalletDbContext dbContext, IDomainEventDispatcher domainEventDispatcher) : ActionFilterAttribute
    {
        private IDbContextTransaction? _transaction;

        /// <summary>
        ///
        /// </summary>
        /// <param name="context"></param>
        /// <param name="next"></param>
        /// <returns></returns>
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var request = context.HttpContext.Request;

            var isReadOnly = request.Method == HttpMethods.Get;

            if (isReadOnly || dbContext.HasActiveTransaction)
            {
                await next();
                return;
            }

            var strategy = dbContext.Database.CreateExecutionStrategy();

            await strategy.ExecuteAsync(async () =>
            {
                _transaction = await dbContext.BeginTransactionAsync();

                try
                {
                    await next(); // اجرای action، اما هنوز commit یا response نشده
                }
                catch (Exception ex)
                {
                    logger?.LogError(ex, "Exception during action. Transaction rolled back.");
                    throw;
                }
            });
        }

        public override async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
        {
            if (_transaction == null || dbContext == null || domainEventDispatcher == null)
            {
                await next(); // یعنی تراکنشی در کار نبوده
                return;
            }

            try
            {
                while (true)
                {
                    var events = dbContext.GetUncommitedEvents();
                    if (!events.Any()) break;

                    foreach (var domainEvent in events)
                    {
                        await domainEventDispatcher.DispatchAsync(domainEvent);
                    }
                }

                await dbContext.CommitTransactionAsync(_transaction);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);

                var result = ServiceResult.Failure(ServiceResultError.InternalServerError(ex.Message));
                context.Result = new JsonResult(result)
                {
                    StatusCode = 500,
                    ContentType = "application/json"
                };
            }

            await next(); // حالا response می‌تونه ارسال بشه
        }
    }
}