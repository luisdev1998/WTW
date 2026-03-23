using Microsoft.Extensions.Logging;
using ClaimsReserving.Interfaces;
using ClaimsReserving.Models;
using ClaimsReserving.Validation;

namespace ClaimsReserving.Repositories;

public class CsvClaimsRepository : IClaimsRepository
{
    private readonly string _filePath;
    private readonly ClaimLineParser _parser;
    private readonly ILogger<CsvClaimsRepository> _logger;
    private readonly List<ClaimRecord> _records = new();
    private readonly List<string> _warnings = new();
    private IReadOnlyList<ClaimRecord>? _cachedRecords;
    private IReadOnlyList<string>? _cachedWarnings;
    private bool _isLoaded;

    public CsvClaimsRepository(string filePath, ClaimLineParser parser, ILogger<CsvClaimsRepository> logger)
    {
        _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        _parser = parser ?? throw new ArgumentNullException(nameof(parser));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _logger.LogInformation("Repository initialized with input file: {FilePath}", _filePath);
    }

    public async Task<IReadOnlyList<ClaimRecord>> GetAllAsync()
    {
        await EnsureLoadedAsync();
        return _cachedRecords ??= _records.AsReadOnly();
    }

    public async Task<IReadOnlyList<string>> GetWarningsAsync()
    {
        await EnsureLoadedAsync();
        return _cachedWarnings ??= _warnings.AsReadOnly();
    }

    private async Task EnsureLoadedAsync()
    {
        if (_isLoaded) return;
        await LoadAsync();
        _isLoaded = true;
    }

    private static async Task<string[]> ReadAllLinesSharedAsync(string path)
    {
        using var stream = new FileStream(
            path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = new StreamReader(stream);

        var lines = new List<string>();
        while (await reader.ReadLineAsync() is { } line)
            lines.Add(line);

        return lines.ToArray();
    }

    private async Task LoadAsync()
    {
        if (!File.Exists(_filePath))
        {
            _logger.LogError("Input file not found: {FilePath}", _filePath);
            throw new FileNotFoundException($"Input file not found: {_filePath}", _filePath);
        }

        _logger.LogInformation("Reading input file: {FilePath}", _filePath);
        var lines = await ReadAllLinesSharedAsync(_filePath);
        _logger.LogInformation("Read {LineCount} line(s) from file.", lines.Length);

        if (lines.Length == 0)
        {
            _logger.LogError("Input file is empty: {FilePath}", _filePath);
            throw new InvalidOperationException("The input file is empty.");
        }

        bool headerSkipped = false;

        for (int i = 0; i < lines.Length; i++)
        {
            int lineNumber = i + 1;
            string line = lines[i].Trim();

            if (string.IsNullOrWhiteSpace(line))
                continue;

            if (!headerSkipped)
            {
                headerSkipped = true;
                if (_parser.IsHeader(line))
                {
                    _logger.LogInformation("Header detected and skipped at line {Line}.", lineNumber);
                    continue;
                }

                _logger.LogInformation("No header detected; treating line {Line} as data.", lineNumber);
            }

            var result = _parser.Parse(line, lineNumber);

            if (result.IsSuccess)
                _records.Add(result.Record!);
            else
            {
                _logger.LogWarning("Parse warning at line {Line}: {Detail}", lineNumber, result.Error);
                _warnings.Add(result.Error!);
            }
        }

        if (_records.Count == 0)
        {
            _logger.LogError("No valid records found in file: {FilePath}", _filePath);
            throw new InvalidOperationException("No valid data records found in the input file.");
        }

        _logger.LogInformation(
            "Parsing complete: {ValidCount} valid record(s), {WarningCount} warning(s).",
            _records.Count, _warnings.Count);
    }
}
