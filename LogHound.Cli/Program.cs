using LogHound.Core;

if (args.Length == 0 || string.IsNullOrWhiteSpace(args[0]))
{
    Console.Error.WriteLine("Укажите путь к файлу лога первым аргументом.");
    return 1;
}

var path = args[0];
CliOptions options;
try
{
    options = CliOptions.Parse(args);
}
catch (ArgumentException error)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}

var candidates = new List<LogEntry>();
long total = 0;
long parsed = 0;

try
{
    foreach (var line in File.ReadLines(path))
    {
        total++;
        var entry = LogParser.Parse(line);
        if (entry is not null)
        {
            parsed++;
            if (options.Codes.Contains(entry.Status))
            {
                candidates.Add(entry);
            }
        }
    }
}
catch (IOException exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
{
    Console.Error.WriteLine($"Файл не найден: {path}");
    return 1;
}
catch (Exception exception) when (exception is IOException or UnauthorizedAccessException
                                  or ArgumentException or NotSupportedException)
{
    Console.Error.WriteLine($"Не удалось прочитать файл «{path}»: {exception.Message}");
    return 1;
}

Console.WriteLine($"Всего строк: {total}");
Console.WriteLine($"Разобрано: {parsed}");
Console.WriteLine($"Не разобрано: {total - parsed}");

var detector = new FailedRequestDetector();
var findings = detector.Detect(candidates, options.Codes, options.Threshold, options.Window);
Console.WriteLine($"Находок: {findings.Count}");
foreach (var finding in findings)
{
    Console.WriteLine($"{finding.Ip} | {finding.Count} | {finding.First:O} | {finding.Last:O}");
}

if (options.ReportPath is string reportPath)
{
    try
    {
        CsvReport.Write(reportPath, path, findings);
    }
    catch (Exception error) when (error is IOException or UnauthorizedAccessException
                                  or ArgumentException or NotSupportedException)
    {
        Console.Error.WriteLine($"Не удалось записать отчёт: {error.Message}");
        return 1;
    }
}

return 0;
