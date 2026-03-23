using System.Globalization;
using ClaimsReserving.Constants;
using ClaimsReserving.Models;

namespace ClaimsReserving.Validation;

/// <summary>
/// Parses a CSV line into a ClaimRecord, validating each field.
/// </summary>
public class ClaimLineParser
{
    public ParseResult Parse(string line, int lineNumber)
    {
        var fields = line.Split(AppConstants.Csv.Delimiter);

        if (fields.Length < AppConstants.Csv.MinFields)
            return ParseResult.Fail($"Line {lineNumber}: Expected at least {AppConstants.Csv.MinFields} fields, found {fields.Length}.");

        string product = fields[0].Trim();
        if (string.IsNullOrWhiteSpace(product))
            return ParseResult.Fail($"Line {lineNumber}: Product name is empty.");

        string originRaw = fields[1].Trim();
        if (!int.TryParse(originRaw, AppConstants.Parsing.YearStyle, CultureInfo.InvariantCulture, out int originYear))
            return ParseResult.Fail($"Line {lineNumber}: Invalid origin year '{originRaw}' (must be an integer).");

        if (originYear < AppConstants.Years.Min || originYear > AppConstants.Years.Max)
            return ParseResult.Fail($"Line {lineNumber}: Origin year {originYear} is outside reasonable range [{AppConstants.Years.Min}-{AppConstants.Years.Max}].");

        string devRaw = fields[2].Trim();
        if (!int.TryParse(devRaw, AppConstants.Parsing.YearStyle, CultureInfo.InvariantCulture, out int devYear))
            return ParseResult.Fail($"Line {lineNumber}: Invalid development year '{devRaw}' (must be an integer).");

        if (devYear < AppConstants.Years.Min || devYear > AppConstants.Years.Max)
            return ParseResult.Fail($"Line {lineNumber}: Development year {devYear} is outside reasonable range [{AppConstants.Years.Min}-{AppConstants.Years.Max}].");

        if (devYear < originYear)
            return ParseResult.Fail($"Line {lineNumber}: Development year ({devYear}) is before origin year ({originYear}).");

        string valueRaw = fields[3].Trim();
        if (!decimal.TryParse(valueRaw, AppConstants.Parsing.ValueStyle, CultureInfo.InvariantCulture, out decimal value))
            return ParseResult.Fail($"Line {lineNumber}: Invalid incremental value '{valueRaw}' (must be a valid number).");

        return ParseResult.Ok(new ClaimRecord(product, originYear, devYear, value));
    }

    public bool IsHeader(string line)
    {
        var fields = line.Split(AppConstants.Csv.Delimiter);
        if (fields.Length < AppConstants.Csv.MinFields) return false;
        return !int.TryParse(fields[1].Trim(), out _);
    }
}
