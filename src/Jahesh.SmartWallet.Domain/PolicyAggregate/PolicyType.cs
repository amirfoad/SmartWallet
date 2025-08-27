using Jahesh.SmartWallet.Domain.Transaction;

namespace Jahesh.SmartWallet.Domain.PolicyAggregate;

public static class PolicyType
{
    /// <summary>
    /// آیا جیب می‌تواند وجه دریافت کند
    /// </summary>
    public const string Deposit = "DPST";

    /// <summary>
    /// بیشترین مبلغ مجاز برای هر تراکنش واریز
    /// </summary>
    public const string DepositMaxAmount = "DPST_MAX";

    /// <summary>
    /// کمترین مبلغ مجاز برای هر تراکنش واریز
    /// </summary>
    public const string DepositMinAmount = "DPST_MIN";

    /// <summary>
    /// آیا کاربر می‌تواند از جیب برداشت کند
    /// </summary>
    public const string Withdraw = "WDWL";

    /// <summary>
    /// بیشترین مبلغ مجاز برای هر تراکنش برداشت
    /// </summary>
    public const string WithdrawMaxAmount = "WDWL_MAX";

    /// <summary>
    /// کمترین مبلغ مجاز برای هر تراکنش برداشت
    /// </summary>
    public const string WithdrawMinAmount = "WDWL_MIN";

    /// <summary>
    /// آیا جیب می‌تواند با سایر سامانه‌ها تسویه انجام دهد
    /// </summary>
    public const string Settlement = "SETL";

    /// <summary>
    /// بیشترین مبلغ مجاز برای تسویه
    /// </summary>
    public const string SettlementMaxAmount = "SETL_MAX";

    /// <summary>
    /// کمترین مبلغ مجاز برای تسویه
    /// </summary>
    public const string SettlementMinAmount = "SETL_MIN";

    /// <summary>
    /// آیا از این جیب می‌توان پرداخت خرید انجام داد
    /// </summary>
    public const string PurchaseOut = "PRCHOUT";

    /// <summary>
    /// بیشترین مبلغ خرید مجاز
    /// </summary>
    public const string PurchaseMaxAmount = "PRCHOUT_MAX";

    /// <summary>
    /// کمترین مبلغ خرید مجاز
    /// </summary>
    public const string PurchaseMinAmount = "PRCHOUT_MIN";

    /// <summary>
    /// آیا جیب مقصد خرید می‌تواند پول دریافت کند
    /// </summary>
    public const string PurchaseIn = "PRCHIN";

    /// <summary>
    /// بیشترین مبلغ ورودی در خرید
    /// </summary>
    public const string PurchaseInMaxAmount = "PRCHIN_MAX";

    /// <summary>
    /// کمترین مبلغ ورودی در خرید
    /// </summary>
    public const string PurchaseInMinAmount = "PRCHIN_MIN";

    /// <summary>
    /// مجوز انتقال پول از این جیب به جیب دیگر
    /// </summary>
    public const string TransferOut = "TRNSOUT";

    /// <summary>
    /// بیشترین مبلغ انتقال خروجی مجاز
    /// </summary>
    public const string TransferOutMaxAmount = "TRNSOUT_MAX";

    /// <summary>
    /// کمترین مبلغ انتقال خروجی مجاز
    /// </summary>
    public const string TransferOutMinAmount = "TRNSOUT_MIN";

    /// <summary>
    /// مجوز دریافت پول از سایر جیب‌ها
    /// </summary>
    public const string TransferIn = "TRNSIN";

    /// <summary>
    /// بیشترین مبلغ انتقال ورودی مجاز
    /// </summary>
    public const string TransferInMaxAmount = "TRNSIN_MAX";

    /// <summary>
    /// کمترین مبلغ انتقال ورودی مجاز
    /// </summary>
    public const string TransferInMinAmount = "TRNSIN_MIN";

    public static List<string> GetRelevantPolicyTypes(TransactionType transactionType)
        => transactionType switch
        {
            TransactionType.ReConciliation => [],
            TransactionType.Deposit => [Deposit, DepositMaxAmount, DepositMinAmount],
            TransactionType.RevertTransferOut => [],
            TransactionType.Withdrawal => [Withdraw, WithdrawMaxAmount, WithdrawMinAmount],
            TransactionType.Transfer => [],
            TransactionType.TransferIn => [TransferIn, TransferInMaxAmount, TransferInMinAmount],
            TransactionType.TransferOut => [TransferOut, TransferOutMaxAmount, TransferOutMinAmount],
            TransactionType.Purchase => [PurchaseOut, PurchaseMaxAmount, PurchaseMinAmount, PurchaseIn, PurchaseInMaxAmount, PurchaseInMinAmount],
            TransactionType.PurchaseIn => [PurchaseIn, PurchaseInMaxAmount, PurchaseInMinAmount],
            TransactionType.PurchaseOut => [PurchaseOut, PurchaseMaxAmount, PurchaseMinAmount],
            _ => throw new ArgumentOutOfRangeException(nameof(transactionType), transactionType, null)
        };

    public static string GetParentPolicy(string policyType)
        => policyType.Split('_')[0];

    public static List<string> GetAllPolicyTypes()
    {
        return new List<string>
        {
            Deposit,
            DepositMaxAmount,
            DepositMinAmount,

            Withdraw,
            WithdrawMaxAmount,
            WithdrawMinAmount,

            Settlement,
            SettlementMaxAmount,
            SettlementMinAmount,

            PurchaseOut,
            PurchaseMaxAmount,
            PurchaseMinAmount,

            PurchaseIn,
            PurchaseInMaxAmount,
            PurchaseInMinAmount,

            TransferOut,
            TransferOutMaxAmount,
            TransferOutMinAmount,

            TransferIn,
            TransferInMaxAmount,
            TransferInMinAmount
        };
    }

    public static string Describe(string policyType)
    {
        return policyType switch
        {
            Deposit => "آیا جیب می‌تواند وجه دریافت کند",
            DepositMaxAmount => "بیشترین مبلغ مجاز برای هر تراکنش واریز",
            DepositMinAmount => "کمترین مبلغ مجاز برای هر تراکنش واریز",

            Withdraw => "آیا کاربر می‌تواند از جیب برداشت کند",
            WithdrawMaxAmount => "بیشترین مبلغ مجاز برای هر تراکنش برداشت",
            WithdrawMinAmount => "کمترین مبلغ مجاز برای هر تراکنش برداشت",

            Settlement => "آیا جیب می‌تواند با سایر سامانه‌ها تسویه انجام دهد",
            SettlementMaxAmount => "بیشترین مبلغ مجاز برای تسویه",
            SettlementMinAmount => "کمترین مبلغ مجاز برای تسویه",

            PurchaseOut => "آیا از این جیب می‌توان پرداخت خرید انجام داد",
            PurchaseMaxAmount => "بیشترین مبلغ خرید مجاز",
            PurchaseMinAmount => "کمترین مبلغ خرید مجاز",

            PurchaseIn => "آیا جیب مقصد خرید می‌تواند پول دریافت کند",
            PurchaseInMaxAmount => "بیشترین مبلغ ورودی در خرید",
            PurchaseInMinAmount => "کمترین مبلغ ورودی در خرید",

            TransferOut => "مجوز انتقال پول از این جیب به جیب دیگر",
            TransferOutMaxAmount => "بیشترین مبلغ انتقال خروجی مجاز",
            TransferOutMinAmount => "کمترین مبلغ انتقال خروجی مجاز",

            TransferIn => "مجوز دریافت پول از سایر جیب‌ها",
            TransferInMaxAmount => "بیشترین مبلغ انتقال ورودی مجاز",
            TransferInMinAmount => "کمترین مبلغ انتقال ورودی مجاز",

            _ => "تعریف نشده"
        };
    }

    public static bool IsValidPolicyType(string policyType)
    {
        return GetAllPolicyTypes().Contains(policyType);
    }
}