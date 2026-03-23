namespace ClaimsReserving.Models;

public class TriangleResult
{
    public int EarliestOriginYear { get; }
    public int NumDevelopmentYears { get; }
    public IReadOnlyList<ProductTriangle> Products { get; }

    public TriangleResult(int earliestOriginYear, int numDevelopmentYears, IReadOnlyList<ProductTriangle> products)
    {
        EarliestOriginYear = earliestOriginYear;
        NumDevelopmentYears = numDevelopmentYears;
        Products = products;
    }
}
