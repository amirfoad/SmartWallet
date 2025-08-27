using ErrorOr;

namespace Jahesh.SmartWallet.Domain.Common.Exceptions;

public class MoneyExceptions
: Exception
{
    private readonly ErrorOr<Money> _error;

    public MoneyExceptions(ErrorOr<Money> error) => _error = error;
}