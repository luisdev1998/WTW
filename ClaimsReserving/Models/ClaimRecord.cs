namespace ClaimsReserving.Models;

public class ClaimRecord
{
    public string Product { get; }
    public int OriginYear { get; }
    public int DevelopmentYear { get; }
    public decimal IncrementalValue { get; }

    public ClaimRecord(string product, int originYear, int developmentYear, decimal incrementalValue)
    {
        Product = product;
        OriginYear = originYear;
        DevelopmentYear = developmentYear;
        IncrementalValue = incrementalValue;
    }
}
