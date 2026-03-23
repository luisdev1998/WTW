using System.Globalization;

namespace ClaimsReserving.Constants;

public static class AppConstants
{
    public static class Csv
    {
        public const int MinFields = 4;
        public const char Delimiter = ',';
    }

    public static class Years
    {
        public const int Min = 1800;
        public const int Max = 2200;
    }

    public static class Parsing
    {
        public const NumberStyles YearStyle = NumberStyles.Integer;
        public const NumberStyles ValueStyle = NumberStyles.Float | NumberStyles.AllowLeadingSign;
    }

    public static class Formatting
    {
        public const string DecimalFormat = "G29";
    }

    public static class ExitCodes
    {
        public const int Success = 0;
        public const int InvalidArguments = 1;
        public const int FileNotFound = 2;
        public const int InvalidData = 3;
        public const int Overflow = 4;
        public const int UnexpectedError = 99;
    }

    public static class Settings
    {
        public const string FileName = "appsettings.json";
        public const string LogFilePathKey = "Logging:LogFilePath";
        public const string MinimumLevelKey = "Logging:MinimumLevel";
        public const string DefaultLogFilePath = "Logs/claims-reserving.log";
        public const string DefaultMinimumLevel = "Information";
    }

    public static class Logging
    {
        public const string ConsoleTemplate =
            "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}";

        public const string FileTemplate =
            "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}";
    }
}
