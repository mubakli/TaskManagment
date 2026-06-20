namespace Core.Results;

public sealed class ErrorResult : Result
{
    public ErrorResult(string message = "") : base(false, message)
    {
    }
}
