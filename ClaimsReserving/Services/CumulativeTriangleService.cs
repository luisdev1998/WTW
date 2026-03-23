using Microsoft.Extensions.Logging;
using ClaimsReserving.Interfaces;
using ClaimsReserving.Models;

namespace ClaimsReserving.Services;

public class CumulativeTriangleService : ITriangleService
{
    private readonly ILogger<CumulativeTriangleService> _logger;

    public CumulativeTriangleService(ILogger<CumulativeTriangleService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public TriangleResult BuildCumulativeTriangles(IReadOnlyList<ClaimRecord> records)
    {
        if (records == null || records.Count == 0)
            throw new ArgumentException("Records collection cannot be null or empty.", nameof(records));

        int minOriginYear = records.Min(r => r.OriginYear);
        int maxDevYear = records.Max(r => r.DevelopmentYear);
        int numDevYears = maxDevYear - minOriginYear + 1;

        _logger.LogInformation(
            "Building triangles: origin range {MinYear}–{MaxDevYear}, {DevYears} development year(s).",
            minOriginYear, maxDevYear, numDevYears);

        var lookup = new Dictionary<(string, int, int), decimal>();
        foreach (var r in records)
        {
            var key = (r.Product, r.OriginYear, r.DevelopmentYear);
            lookup[key] = lookup.TryGetValue(key, out var existing) ? existing + r.IncrementalValue : r.IncrementalValue;
        }

        var productNames = records.Select(r => r.Product).Distinct().OrderBy(n => n).ToList();
        var products = new List<ProductTriangle>();

        _logger.LogInformation("Found {ProductCount} product(s): {Products}",
            productNames.Count, string.Join(", ", productNames));

        foreach (var product in productNames)
        {
            var values = new List<decimal>();

            for (int originYear = minOriginYear; originYear <= maxDevYear; originYear++)
            {
                int devPeriods = numDevYears - (originYear - minOriginYear);
                decimal cumulative = 0;

                for (int d = 1; d <= devPeriods; d++)
                {
                    if (lookup.TryGetValue((product, originYear, originYear + d - 1), out var inc))
                        cumulative += inc;
                    values.Add(cumulative);
                }
            }

            products.Add(new ProductTriangle(product, values));
            _logger.LogInformation("  Product '{Product}': accumulated {Count} cumulative value(s).", product, values.Count);
        }

        return new TriangleResult(minOriginYear, numDevYears, products);
    }
}
