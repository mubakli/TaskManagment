namespace Core.Results;

public sealed class ErrorDataResult<T> : DataResult<T>
{
    public ErrorDataResult(string message = "") : base(default, false, message)
    {
    }
}
