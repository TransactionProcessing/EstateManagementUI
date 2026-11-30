namespace TransactionProcessing.UnionResults;

public static class ResultHelpers
{
    public static ErrorList CreateFailure(Result result) => new(result.GetErrors());

    public static ErrorList CreateFailure<T>(Result<T> result) => new(result.GetErrors());
}

public static class ResultValueExtensions
{
    public static T GetData<T>(this Result<T> result) => result.Value is Success<T> success
        ? success.Value
        : throw new InvalidOperationException("A failed result has no success value.");
}
