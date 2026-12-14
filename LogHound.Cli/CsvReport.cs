using LogHound.Core;

internal static class CsvReport
{
    public static void Write(string path, string inputPath, IReadOnlyList<Finding> findings)
    {
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        string destination = Path.GetFullPath(path);
        if (string.Equals(destination, Path.GetFullPath(inputPath), comparison))
        {
            throw new ArgumentException("Укажите для отчёта отдельный файл.");
        }

        using var writer = new StreamWriter(destination);
        writer.WriteLine("ip,count,first,last");
        foreach (var item in findings)
        {
            writer.WriteLine($"{item.Ip},{item.Count},{item.First:O},{item.Last:O}");
        }
    }
}
