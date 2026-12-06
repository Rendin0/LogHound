using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
static class LogParser
{
    static bool TryParse(string line, out LogEntry entry)
    { 
        entry = new LogEntry();

        if (String.IsNullOrWhiteSpace(line)) return false;

        int ip_end = line.IndexOf(' ');
        entry.Ip = line.Substring(0, ip_end);

        int date_start = line.IndexOf('[', ip_end);
        int date_end = line.IndexOf(']', date_start);
        string date = line.Substring(date_start, date_end - date_start);
        if (!DateTimeOffset.TryParse(date, out DateTimeOffset parse_time)) return false;
        entry.Time = parse_time;

        int method_start = line.IndexOf('"',date_end);
        int method_end = line.IndexOf(' ', method_start);
        entry.Method = line.Substring(method_start, method_end - method_start);

        int path_start = method_end;
        int path_end = line.IndexOf(' ', path_start);
        entry.Path = line.Substring(path_start, path_end - path_start);

        return true;
    }
}