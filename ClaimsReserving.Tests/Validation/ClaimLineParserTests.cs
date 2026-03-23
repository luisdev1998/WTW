using Xunit;
using ClaimsReserving.Validation;

namespace ClaimsReserving.Tests.Validation;

public class ClaimLineParserTests
{
    private readonly ClaimLineParser _parser = new();

    [Fact]
    public void Parse_ValidLine_ReturnsRecord()
    {
        var result = _parser.Parse("Comp, 1992, 1993, 170.0", 1);

        Assert.True(result.IsSuccess);
        Assert.Equal("Comp", result.Record!.Product);
        Assert.Equal(1992, result.Record.OriginYear);
        Assert.Equal(1993, result.Record.DevelopmentYear);
        Assert.Equal(170.0m, result.Record.IncrementalValue);
    }

    [Fact]
    public void Parse_NegativeValue_IsAccepted()
    {
        var result = _parser.Parse("Prod, 2000, 2001, -500.75", 1);

        Assert.True(result.IsSuccess);
        Assert.Equal(-500.75m, result.Record!.IncrementalValue);
    }

    [Fact]
    public void Parse_LettersInOriginYear_Fails()
    {
        var result = _parser.Parse("Prod, abc, 1993, 100", 7);

        Assert.False(result.IsSuccess);
        Assert.Contains("Invalid origin year 'abc'", result.Error!);
    }

    [Fact]
    public void Parse_LettersInValue_Fails()
    {
        var result = _parser.Parse("Prod, 1992, 1993, hello", 9);

        Assert.False(result.IsSuccess);
        Assert.Contains("Invalid incremental value 'hello'", result.Error!);
    }

    [Fact]
    public void Parse_DevYearBeforeOriginYear_Fails()
    {
        var result = _parser.Parse("Prod, 2005, 2000, 100", 10);

        Assert.False(result.IsSuccess);
        Assert.Contains("before origin year", result.Error!);
    }
}
