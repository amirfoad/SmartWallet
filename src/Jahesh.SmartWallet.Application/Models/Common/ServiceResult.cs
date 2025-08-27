using System.ComponentModel;
using System.Text.Json.Serialization;
using ErrorOr;

namespace Jahesh.SmartWallet.Application.Models.Common;

public record ServiceResult
{
    [DefaultValue(false)]
    public bool IsSuccess { get; init; } = false;

    public List<ServiceResultError>? Errors { get; init; }
    protected ServiceResult(bool isSuccess, List<ServiceResultError>? errors)
    {
        IsSuccess = isSuccess;
        Errors = errors;
    }
    protected ServiceResult(bool isSuccess, IEnumerable<ServiceResultError> errors)
    {
        IsSuccess = isSuccess;
        Errors = errors.ToList();
    }
    protected ServiceResult(bool isSuccess, ServiceResultError errors)
    {
        IsSuccess = isSuccess;
        Errors = new() { errors };
    }

    public static ServiceResult Failure(List<ServiceResultError>? errors)
        => new(false, errors);

    public static ServiceResult Failure(IEnumerable<ServiceResultError> errors)
        => new(false, errors);

    public static ServiceResult Failure(ServiceResultError errors)
        => new(false, errors);
    public static ServiceResult Failure(Error errors)
        => new(false, (ServiceResultError)errors);
    public static ServiceResult Failure(List<Error> errors) =>
        Failure(errors.Select(e => (ServiceResultError)e).ToList());
}
public record ServiceResult<T> : ServiceResult
{
    [JsonIgnore]
    public T? Data { get; init; }
    protected ServiceResult(bool isSuccess, List<ServiceResultError>? errors, T data)
        : base(isSuccess, errors)
    {
        Data = data;
    }
    protected ServiceResult(bool isSuccess, List<ServiceResultError>? errors)
        : base(isSuccess, errors) { }
}

public record ServiceCommandResult<T> : ServiceResult<T>
{
    public string ReferenceId { get; init; }

    private ServiceCommandResult(string referenceId, bool isSuccess, List<ServiceResultError>? errors, T data)
        : base(isSuccess, errors, data)
    {
        ReferenceId = referenceId;
    }
    private ServiceCommandResult(string referenceId, bool isSuccess, List<ServiceResultError>? errors)
      : base(isSuccess, errors)
    {
        ReferenceId = referenceId;
    }
    public static ServiceCommandResult<T> Success(string referenceId, T data) =>
        new(referenceId, true, null, data);

    public static ServiceCommandResult<T> Failure(string referenceId, List<ServiceResultError> errors) =>
        new(referenceId, false, errors);

    public static ServiceCommandResult<T> Failure(string referenceId, List<Error> errors) =>
        Failure(referenceId, errors.Select(e => (ServiceResultError)e).ToList());

    public static ServiceCommandResult<T> Failure(string referenceId, ServiceResultError error) =>
        new(referenceId, false, [error]);

    public static ServiceCommandResult<T> Failure(string referenceId, Error error) =>
        Failure(referenceId, (ServiceResultError)error);

    public static implicit operator ServiceCommandResult<T>(T data) => Success(string.Empty, data);

    public static ServiceCommandResult<T> FromObject(object result)
    {
        if (result is ServiceCommandResult<T> commandResult)
            return commandResult;

        if (result is ServiceCommandResult objectResult)
            return Failure(objectResult.ReferenceId, objectResult.Errors);

        if (result is ServiceCommandResult<object> objectResult2)
            return Failure(objectResult2.ReferenceId, objectResult2.Errors);

        if (result.GetType() == typeof(ServiceCommandResult<T>))
            return (ServiceCommandResult<T>)result;

        throw new Exception("Invalid ServiceCommandResult");
    }
}

public record ServiceCommandResult : ServiceCommandResult<object>
{
    protected ServiceCommandResult(ServiceCommandResult<object> original) : base(original)
    {
        Data = null;
    }
}
public record ServiceQueryResult<T> : ServiceResult<T>
{
    private ServiceQueryResult(bool isSuccess, List<ServiceResultError>? errors, T data)
        : base(isSuccess, errors, data) { }
    private ServiceQueryResult(bool isSuccess, List<ServiceResultError>? errors)
    : base(isSuccess, errors) { }

    public static ServiceQueryResult<T> Success(T data) =>
        new(true, null, data);

    public static ServiceQueryResult<T> Failure(List<ServiceResultError> errors) =>
        new(false, errors);

    public static ServiceQueryResult<T> Failure(List<Error> errors) =>
        Failure(errors.Select(e => (ServiceResultError)e).ToList());

    public static ServiceQueryResult<T> Failure(ServiceResultError error) =>
        new(false, [error]);

    public static ServiceQueryResult<T> Failure(Error error) =>
        Failure((ServiceResultError)error);

    public static implicit operator ServiceQueryResult<T>(T data) => Success(data);
}