using System;
using System.Collections.Generic;
using System.Text;

 class LogEntry
{
    internal string Ip { get; set; }
    internal DateTimeOffset Time { get; set; }
    internal string Method { get; set; }
    internal string Path { get; set; }
    internal int Status { get; set; }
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