using System;
using System.Collections.Generic;
using System.Text;

public class LogEntry
{
    public string Ip { get; set; } = string.Empty;
    public DateTimeOffset Time { get; set; }
    public string Method { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public int Status { get; set; }

    internal LogEntry(string ip, DateTimeOffset time, string method, string path, int status)
    {
        Ip = ip;
        Time = time;
        Method = method;
        Path = path;
        Status = status;
    }

    internal LogEntry() { }
}
