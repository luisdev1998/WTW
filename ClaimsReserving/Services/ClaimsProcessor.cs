using Microsoft.Extensions.Logging;
using ClaimsReserving.Constants;
using ClaimsReserving.Interfaces;

namespace ClaimsReserving.Services;

public class ClaimsProcessor : IClaimsProcessor
{
    private readonly IClaimsRepository _repository;
    private readonly ITriangleService _triangleService;
    private readonly IResultWriter _writer;
    private readonly ILogger<ClaimsProcessor> _logger;

    public ClaimsProcessor(
        IClaimsRepository repository,
        ITriangleService triangleService,
        IResultWriter writer,
        ILogger<ClaimsProcessor> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _triangleService = triangleService ?? throw new ArgumentNullException(nameof(triangleService));
        _writer = writer ?? throw new ArgumentNullException(nameof(writer));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<int> ProcessAsync()
    {
        var records = await _repository.GetAllAsync();
        var warnings = await _repository.GetWarningsAsync();

        _logger.LogInformation("Read {Count} valid record(s).", records.Count);

        if (warnings.Count > 0)
        {
            ReportWarnings(warnings);
            _logger.LogError("Aborting: {Count} validation error(s) found. No output generated.", warnings.Count);
            return AppConstants.ExitCodes.InvalidData;
        }

        var result = _triangleService.BuildCumulativeTriangles(records);
        _logger.LogInformation(
            "Built {ProductCount} triangle(s) (origin: {OriginYear}, dev years: {DevYears}).",
            result.Products.Count, result.EarliestOriginYear, result.NumDevelopmentYears);

        await _writer.WriteAsync(result);
        _logger.LogInformation("Output written successfully.");

        return AppConstants.ExitCodes.Success;
    }

    private void ReportWarnings(IReadOnlyList<string> warnings)
    {
        foreach (var warning in warnings)
            _logger.LogError("  {Detail}", warning);
    }
}
