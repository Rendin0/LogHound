namespace LogHound.Core;
using System.Globalization;
public class LogEntry
{
     public string Ip { get; set; }
    public DateTimeOffset Time { get; set; }
    public string Method { get; set; }
    public string Path { get; set; }
    public string Protocol { get; set; }
    public int Status { get; set; }
    public long Size { get; set; }
    public LogEntry(string ip, DateTimeOffset time, string method, string path, string protocol,int status, long size)
    {
        Ip = ip;
        Time = time;
        Method = method;
        Path = path;
        Protocol = protocol;
        Status = status;
        Size = size;
    }
} 
public static class LogParser
{
    public static LogEntry? Parse(string line)
    {
       if (string.IsNullOrWhiteSpace(line))
            return null;

        int firstDashIndex = line.IndexOf(" - - ");
        if (firstDashIndex == -1)
            return null;

        string ip = line.Substring(0, firstDashIndex).Trim();
        if (string.IsNullOrEmpty(ip))
            return null;

        int dateStartIndex = line.IndexOf('[', firstDashIndex + 5);
        if (dateStartIndex == -1)
            return null;

        int dateEndIndex = line.IndexOf(']', dateStartIndex);
        if (dateEndIndex == -1)
            return null;

        string dateTimeString = line.Substring(
            dateStartIndex + 1,
            dateEndIndex - dateStartIndex - 1);

        DateTimeOffset time;
        if (!DateTimeOffset.TryParseExact(
                dateTimeString,
                "dd/MMM/yyyy:HH:mm:ss zzz",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out time))
            return null;
        int requestStartIndex = line.IndexOf('"', dateEndIndex + 1);
        if (requestStartIndex == -1)
            return null;

        int requestEndIndex = line.IndexOf('"', requestStartIndex + 1);
        if (requestEndIndex == -1)
            return null;

        string[] requestParts = line
            .Substring(requestStartIndex + 1, requestEndIndex - requestStartIndex - 1)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (requestParts.Length != 3)
            return null;

        string method = requestParts[0];
        string path = requestParts[1];
        string protocol = requestParts[2];

        string[] statusAndSize = line
            .Substring(requestEndIndex + 1)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (statusAndSize.Length < 2)
            return null;

        if (!int.TryParse(statusAndSize[0], out int status))
            return null;

        if (!long.TryParse(statusAndSize[1], out long size))
            return null;

        return new LogEntry(ip, time, method, path, protocol, status, size);
    }
}