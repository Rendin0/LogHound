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
        if (ip_end == -1 ) return false;
        entry.Ip = line.Substring(0, ip_end);

        int date_start = line.IndexOf('[', ip_end) + 1;
        if (date_start == -1) return false;
        int date_end = line.IndexOf(']', date_start) - 1;
        if (date_end == -1) return false;
        string date = line.Substring(date_start, date_end - date_start);
        if (!DateTimeOffset.TryParse(date, out DateTimeOffset parse_time)) return false;
        entry.Time = parse_time;

        int method_start = line.IndexOf('"',date_end)+1;
        if (method_start == -1) return false;
        int method_end = line.IndexOf(' ', method_start) - 1;
        if(method_end == -1) return false;
        entry.Method = line.Substring(method_start, method_end - method_start);

        int path_start = line.IndexOf(' ', method_start) + 1;
        int path_end = line.IndexOf(' ', path_start) -1;
        if (path_end == -1) return false;
        entry.Path = line.Substring(path_start, path_end - path_start);

        return true;
    }
}
