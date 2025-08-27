public class Money
{
    public decimal Amount { get; private set; }
    public Currency Currency { get; private set; }

    public Money(decimal amount, Currency currency)
    {
        if (amount < 0) throw new ArgumentException("Amount cannot be negative.");
        Amount = amount;
        Currency = currency ?? throw new ArgumentException("Currency cannot be null.");
    }

    public static Money operator +(Money m1, Money m2)
    {
        if (m1.Currency.Code != m2.Currency.Code)
            throw new InvalidOperationException("Currencies must be the same.");
        
        return new Money(m1.Amount + m2.Amount, m1.Currency);
    }

    public static Money operator -(Money m1, Money m2)
    {
        if (m1.Currency.Code != m2.Currency.Code)
            throw new InvalidOperationException("Currencies must be the same.");
        
        if (m1.Amount < m2.Amount)
            throw new InvalidOperationException("Insufficient funds.");

        return new Money(m1.Amount - m2.Amount, m1.Currency);
    }
}

public class Currency
{
    public string Code { get; private set; }

    public Currency(string code)
    {
        if (string.IsNullOrEmpty(code)) throw new ArgumentException("Currency code cannot be empty.");
        Code = code;
    }

    // برای مقایسه دو ارز
    public override bool Equals(object obj)
    {
        return obj is Currency currency && currency.Code == this.Code;
    }

    public override int GetHashCode()
    {
        return Code.GetHashCode();
    }
}
using System;

public class Transaction
{
    public Guid Id { get; private set; }
    public Guid WalletId { get; private set; }
    public string Currency { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public TransactionType Type { get; private set; }
    public TransactionStatus Status { get; private set; }

    public Transaction(Guid walletId, string currency, decimal amount, TransactionType type)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be greater than 0.");
        if (string.IsNullOrEmpty(currency)) throw new ArgumentException("Currency must be specified.");

        Id = Guid.NewGuid();
        WalletId = walletId;
        Currency = currency;
        Amount = amount;
        CreatedAt = DateTime.UtcNow;
        Type = type;
        Status = TransactionStatus.Pending;
    }

    public void Complete()
    {
        Status = TransactionStatus.Completed;
    }

    public void Fail()
    {
        Status = TransactionStatus.Failed;
    }
}

public enum TransactionType
{
    Deposit,
    Withdrawal,
    Transfer
}

public enum TransactionStatus
{
    Pending,
    Completed,
    Failed
}
using System;

public class Pocket
{
    public Guid Id { get; private set; }
    public string Currency { get; private set; }
    public decimal Balance { get; private set; }

    public Pocket(string currency)
    {
        if (string.IsNullOrEmpty(currency)) throw new ArgumentException("Currency must be specified.");

        Id = Guid.NewGuid();
        Currency = currency;
        Balance = 0;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be greater than 0.");
        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be greater than 0.");
        if (Balance < amount) throw new InvalidOperationException("Insufficient balance.");
        Balance -= amount;
    }
}
using System;
using System.Collections.Generic;
using System.Linq;

public class Wallet
{
    public Guid Id { get; private set; }
    private List<Pocket> Pockets { get; set; }

    public Wallet()
    {
        Id = Guid.NewGuid();
        Pockets = new List<Pocket>();
    }

    public Pocket AddOrGetPocket(string currency)
    {
        var pocket = Pockets.FirstOrDefault(p => p.Currency == currency);
        if (pocket == null)
        {
            pocket = new Pocket(currency);
            Pockets.Add(pocket);
        }
        return pocket;
    }

    public IReadOnlyList<Pocket> GetPockets() => Pockets.AsReadOnly();
}



Wallet:

Wallet به عنوان Aggregate Root عمل می‌کند و تنها از طریق این موجودیت می‌توان به Pocket‌ها دسترسی پیدا کرد.

عملیات‌هایی مانند AddOrGetPocket به این صورت است که اگر Pocket از قبل وجود داشته باشد، آن را باز می‌گرداند و در غیر این صورت یک Pocket جدید ایجاد می‌کند.

Pocket:

Pocket موجودیتی است که به ازای هر ارز یک موجودی (Balance) دارد و عملیات‌های واریز (Deposit) و برداشت (Withdraw) در این سطح انجام می‌شود.

Transaction:

Transaction مربوط به تراکنش‌های مالی است که به یک Wallet و یک ارز خاص تعلق دارد.

این کلاس می‌تواند Deposit, Withdrawal, و Transfer باشد و وضعیت تراکنش (Pending, Completed, Failed) را مدیریت می‌کند.

Currency و Money:

Currency به عنوان یک Value Object تعریف شده که نوع ارز را نشان می‌دهد.

Money یک Value Object است که می‌تواند مبلغ‌ها را مدیریت کند و عمل جمع و تفریق برای ارزهای مشابه را انجام می‌دهد.