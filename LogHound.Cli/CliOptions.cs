internal sealed class CliOptions
{
    public HashSet<int> Codes { get; private set; } = [401];
    public int Threshold { get; private set; } = 5;
    public string? ReportPath { get; private set; }
    public TimeSpan Window { get; private set; } = TimeSpan.FromSeconds(60);

    public static CliOptions Parse(string[] args)
    {
        var options = new CliOptions();
        for (int i = 1; i < args.Length; i += 2)
        {
            string key = args[i];
            if (i + 1 >= args.Length || string.IsNullOrWhiteSpace(args[i + 1]) ||
                args[i + 1].StartsWith("--", StringComparison.Ordinal))
            {
                throw new ArgumentException($"Укажите значение для {key}.");
            }

            string value = args[i + 1];
            switch (key)
            {
                case "--codes":
                    options.Codes.Clear();
                    foreach (string item in value.Split(','))
                    {
                        if (!int.TryParse(item, out int code) || code is < 100 or > 599)
                        {
                            throw new ArgumentException("Для --codes укажите HTTP-коды через запятую.");
                        }
                        options.Codes.Add(code);
                    }
                    break;
                case "--threshold":
                    if (!int.TryParse(value, out int threshold) || threshold < 1)
                    {
                        throw new ArgumentException("--threshold должен быть целым числом от 1.");
                    }
                    options.Threshold = threshold;
                    break;
                case "--window":
                    if (!int.TryParse(value, out int seconds) || seconds < 0)
                    {
                        throw new ArgumentException("--window задаётся целым числом секунд от 0.");
                    }
                    options.Window = TimeSpan.FromSeconds(seconds);
                    break;
                case "--report":
                    options.ReportPath = value;
                    break;
                default:
                    throw new ArgumentException($"Неизвестный параметр {key}.");
            }
        }

        return options;
    }
}
