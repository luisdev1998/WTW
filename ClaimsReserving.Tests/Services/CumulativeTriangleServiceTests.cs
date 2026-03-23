using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
using ClaimsReserving.Models;
using ClaimsReserving.Services;

namespace ClaimsReserving.Tests.Services;

public class CumulativeTriangleServiceTests
{
    private readonly CumulativeTriangleService _service = new(NullLogger<CumulativeTriangleService>.Instance);

    [Fact]
    public void Build_PdfExample_MatchesExpectedOutput()
    {
        var records = new List<ClaimRecord>
        {
            new("Comp", 1992, 1992, 110.0m),
            new("Comp", 1992, 1993, 170.0m),
            new("Comp", 1993, 1993, 200.0m),
            new("Non-Comp", 1990, 1990, 45.2m),
            new("Non-Comp", 1990, 1991, 64.8m),
            new("Non-Comp", 1990, 1993, 37.0m),
            new("Non-Comp", 1991, 1991, 50.0m),
            new("Non-Comp", 1991, 1992, 75.0m),
            new("Non-Comp", 1991, 1993, 25.0m),
            new("Non-Comp", 1992, 1992, 55.0m),
            new("Non-Comp", 1992, 1993, 85.0m),
            new("Non-Comp", 1993, 1993, 100.0m),
        };

        var result = _service.BuildCumulativeTriangles(records);

        Assert.Equal(1990, result.EarliestOriginYear);
        Assert.Equal(4, result.NumDevelopmentYears);
        Assert.Equal(2, result.Products.Count);

        var comp = result.Products.First(p => p.ProductName == "Comp");
        Assert.Equal(
            new decimal[] { 0, 0, 0, 0, 0, 0, 0, 110, 280, 200 },
            comp.CumulativeValues);

        var nonComp = result.Products.First(p => p.ProductName == "Non-Comp");
        Assert.Equal(
            new decimal[] { 45.2m, 110m, 110m, 147m, 50m, 125m, 150m, 55m, 140m, 100m },
            nonComp.CumulativeValues);
    }

    [Fact]
    public void Build_AccumulatesLeftToRight()
    {
        var records = new List<ClaimRecord>
        {
            new("A", 2000, 2000, 10m),
            new("A", 2000, 2001, 20m),
            new("A", 2000, 2002, 30m),
        };

        var result = _service.BuildCumulativeTriangles(records);

        Assert.Equal(new decimal[] { 10, 30, 60, 0, 0, 0 }, result.Products[0].CumulativeValues);
    }

    [Fact]
    public void Build_MissingIncrementalValues_TreatedAsZero()
    {
        var records = new List<ClaimRecord>
        {
            new("A", 2000, 2000, 100m),
            new("A", 2000, 2002, 50m),
        };

        var result = _service.BuildCumulativeTriangles(records);

        var values = result.Products[0].CumulativeValues;
        Assert.Equal(100m, values[0]);
        Assert.Equal(100m, values[1]);
        Assert.Equal(150m, values[2]);
    }

    [Fact]
    public void Build_DuplicateRecords_AreSummed()
    {
        var records = new List<ClaimRecord>
        {
            new("A", 2000, 2000, 60m),
            new("A", 2000, 2000, 40m),
        };

        var result = _service.BuildCumulativeTriangles(records);

        Assert.Equal(new decimal[] { 100m }, result.Products[0].CumulativeValues);
    }

    [Fact]
    public void Build_NegativeValues_AccumulateCorrectly()
    {
        var records = new List<ClaimRecord>
        {
            new("A", 2000, 2000, -100m),
            new("A", 2000, 2001, 250m),
        };

        var result = _service.BuildCumulativeTriangles(records);

        Assert.Equal(new decimal[] { -100, 150, 0 }, result.Products[0].CumulativeValues);
    }
}
