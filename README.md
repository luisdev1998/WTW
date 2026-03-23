# WTW Claims Reserving
Console application that reads incremental claims data from a CSV file, converts it to cumulative claims triangles, and writes the result to another CSV file.

## How to run
dotnet run --project ClaimsReserving -- <input_file> <output_file>

Example:
dotnet run --project ClaimsReserving -- Data/sample-input.csv Data/sample-output.csv

## Input format
CSV with 4 columns: `Product, Origin Year, Development Year, Incremental Value`

Product, Origin Year, Development Year, Incremental Value
Comp,1992,1992,110
Comp,1992,1993,170
Comp,1993,1993,200
Non-Comp,1990,1990,45.2

## Output format

First line: `<earliest origin year>, <number of development years>`
Following lines: `<product>, <cumulative values...>` (triangle flattened row by row)

1990, 4
Comp, 0, 0, 0, 0, 0, 0, 0, 110, 280, 200
Non-Comp, 45.2, 110, 110, 147, 50, 125, 150, 55, 140, 100

## Configuration

Edit `ClaimsReserving/appsettings.json`:

json
{
  "Logging": {
    "LogFilePath": "Logs/claims-reserving.log",
    "MinimumLevel": "Information"
  }
}

Log levels: `Verbose`, `Debug`, `Information`, `Warning`, `Error`, `Fatal`

## Tests

dotnet test
