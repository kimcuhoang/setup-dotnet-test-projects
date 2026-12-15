namespace DNP.ThisIsAMainService.Common.ResultPattern;

public class SliceResult
{
    public bool IsSuccess { get; }
    public Reason? Reason { get; }

    protected SliceResult(bool isSuccess, Reason? reason)
    {
        IsSuccess = isSuccess;
        Reason = reason;
    }

    public IResult ToTypedResult(Func<IResult> onSuccess)
    {
        return this.IsSuccess
            ? onSuccess()
            : this.Reason!.Type switch
            {
                ReasonType.NotFound => TypedResults.Problem(statusCode: StatusCodes.Status404NotFound, detail: this.Reason.Message),
                ReasonType.Forbidden => TypedResults.Problem(statusCode: StatusCodes.Status403Forbidden, detail: this.Reason.Message),
                ReasonType.Conflict => TypedResults.Problem(statusCode: StatusCodes.Status409Conflict, detail: this.Reason.Message),
                ReasonType.NotAcceptable => TypedResults.Problem(statusCode: StatusCodes.Status406NotAcceptable, detail: this.Reason.Message),
                _ => TypedResults.Problem(statusCode: StatusCodes.Status500InternalServerError, detail: "An unexpected error occurred.")
            };
    }

    public static SliceResult Success() => new(true, null);
    public static SliceResult Failure(Reason reason) => new(false, reason);
}

public sealed class SliceResult<T> : SliceResult
{
    public T? Value { get; }

    private SliceResult(bool isSuccess, T? value, Reason? reason) : base(isSuccess, reason)
    {
        Value = value;
    }

    public IResult ToTypedResult(Func<T?, IResult> onSuccess)
    {
        return this.IsSuccess
            ? onSuccess(this.Value!)
            : this.Reason!.Type switch
            {
                ReasonType.NotFound => TypedResults.Problem(statusCode: StatusCodes.Status404NotFound, detail: this.Reason.Message),
                ReasonType.Forbidden => TypedResults.Problem(statusCode: StatusCodes.Status403Forbidden, detail: this.Reason.Message),
                ReasonType.Conflict => TypedResults.Problem(statusCode: StatusCodes.Status409Conflict, detail: this.Reason.Message),
                ReasonType.NotAcceptable => TypedResults.Problem(statusCode: StatusCodes.Status406NotAcceptable, detail: this.Reason.Message),
                _ => TypedResults.Problem(statusCode: StatusCodes.Status500InternalServerError, detail: "An unexpected error occurred.")
            };
    }

    public static SliceResult<T> Success(T value) => new(true, value, null);
    public static new SliceResult<T> Failure(Reason reason) => new(false, default, reason);
}