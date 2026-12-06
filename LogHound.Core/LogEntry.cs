using System;
using System.Collections.Generic;
using System.Text;

public class LogEntry
{
    public string Ip { get; set; }
    public DateTimeOffset Time { get; set; }
    public string Method { get; set; }
    public string Path { get; set; }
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