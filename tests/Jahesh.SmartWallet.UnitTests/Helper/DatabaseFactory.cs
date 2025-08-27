using Jahesh.SmartWallet.Domain.Contracts;
using Jahesh.SmartWallet.Domain.DomainEvents;
using Jahesh.SmartWallet.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Jahesh.SmartWallet.UnitTests.Helper
{
    public class DatabaseFactory
    {
        private SmartWalletDbContext? _dbContext;

        public SmartWalletDbContext Context
        {
            get
            {
                if (_dbContext is null)
                {
                    var options = new DbContextOptionsBuilder<SmartWalletDbContext>()
                        .UseInMemoryDatabase("SmartWalletTestDb")
                        .Options;
                    _dbContext = new SmartWalletDbContext(options);
                    _dbContext.Database.EnsureCreated();
                }

                return _dbContext;
            }
        }

        public List<IDomainEvent> TransactionEvents => Context.GetUncommitedEvents();

        public List<WalletTransactionEvent> WalletTransactionsEvents => Context.GetUncommitedEvents()
            .OfType<WalletTransactionEvent>()
            .ToList();
    }
}