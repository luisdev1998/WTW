namespace ClaimsReserving.Models;

public class ParseResult
{
    public ClaimRecord? Record { get; }
    public string? Error { get; }
    public bool IsSuccess => Error == null;

    private ParseResult(ClaimRecord? record, string? error)
    {
        Record = record;
        Error = error;
    }

    public static ParseResult Ok(ClaimRecord record) => new(record, null);
    public static ParseResult Fail(string error) => new(null, error);
}
