using System.Globalization;
using System.Text;
using Microsoft.Extensions.Logging;
using ClaimsReserving.Constants;
using ClaimsReserving.Interfaces;
using ClaimsReserving.Models;

namespace ClaimsReserving.Writers;

public class CsvResultWriter : IResultWriter
{
    private readonly string _outputPath;
    private readonly ILogger<CsvResultWriter> _logger;

    public CsvResultWriter(string outputPath, ILogger<CsvResultWriter> logger)
    {
        _outputPath = outputPath ?? throw new ArgumentNullException(nameof(outputPath));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _logger.LogInformation("Writer initialized with output file: {OutputPath}", _outputPath);
    }

    public async Task WriteAsync(TriangleResult result)
    {
        _logger.LogInformation("Writing cumulative output for {ProductCount} product(s).", result.Products.Count);

        var sb = new StringBuilder();

        sb.AppendLine($"{result.EarliestOriginYear}, {result.NumDevelopmentYears}");

        foreach (var product in result.Products)
        {
            sb.Append(product.ProductName);

            foreach (var value in product.CumulativeValues)
            {
                sb.Append(", ");
                sb.Append(FormatDecimal(value));
            }

            sb.AppendLine();
            _logger.LogInformation(
                "  Product '{Product}': {ValueCount} cumulative value(s) written.",
                product.ProductName, product.CumulativeValues.Count);
        }

        await File.WriteAllTextAsync(_outputPath, sb.ToString(), Encoding.UTF8);
        _logger.LogInformation("Output file written successfully: {OutputPath}", _outputPath);
    }

    private static string FormatDecimal(decimal value)
    {
        return value.ToString(AppConstants.Formatting.DecimalFormat, CultureInfo.InvariantCulture);
    }
}
