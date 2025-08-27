using ErrorOr;

namespace Jahesh.SmartWallet.Application.Models.Common;

public readonly struct ServiceResultError
{
    private ServiceResultError(string error, string code)
    {
        Error = error;
        Code = code;
    }

    public string Error { get; }
    public string Code { get; }

    public static ServiceResultError Create(string error, string code) => new(error, code);

    public static ServiceResultError BadRequest(string? error = "Bad request") => new(error!, "BAD_REQUEST");

    public static ServiceResultError InternalServerError(string? error = "Internal server error") => new(error!, "INTERNAL_SERVER-ERROR");

    public static ServiceResultError NotFound(string? error = "Not found") => new(error!, "NOT_FOUND");

    public static IEnumerable<ServiceResultError> FromModelStateErrors(IDictionary<string, string[]> modelStateErrors)
    {
        foreach (var entry in modelStateErrors)
        {
            foreach (var message in entry.Value)
            {
                yield return Create(message, "VALIDATION_ERROR");
            }
        }
    }

    public static explicit operator ServiceResultError(Error error) => new(error.Description, error.Code);
}