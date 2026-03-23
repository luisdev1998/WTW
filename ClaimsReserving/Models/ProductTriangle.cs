namespace ClaimsReserving.Models;

public class ProductTriangle
{
    public string ProductName { get; }
    public IReadOnlyList<decimal> CumulativeValues { get; }

    public ProductTriangle(string productName, IReadOnlyList<decimal> cumulativeValues)
    {
        ProductName = productName;
        CumulativeValues = cumulativeValues;
    }
}
