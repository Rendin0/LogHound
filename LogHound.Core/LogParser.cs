using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Text;
public static class LogParser
{
    public static bool TryParse(string line, out LogEntry entry)
    {
        entry = new LogEntry();
        try
        {

            if (String.IsNullOrWhiteSpace(line)) return false;

            int ip_end = line.IndexOf(' ');
            if (ip_end == -1) return false;

            int date_start = line.IndexOf('[', ip_end);
            if (date_start == -1) return false;
            date_start++;
            int date_end = line.IndexOf(']', date_start);
            if (date_end == -1) return false;
            string date = line.Substring(date_start, date_end - date_start);
            DateTimeOffset parse_time;
            if (!DateTimeOffset.TryParseExact(date, "dd/MMM/yyyy:HH:mm:ss zzz", null, DateTimeStyles.None, out parse_time)) return false;
            int method_start = line.IndexOf('"', date_end);
            if (method_start == -1) return false;
            method_start++;
            int method_end = line.IndexOf(' ', method_start);
            if (method_end == -1) return false;

            int path_start = line.IndexOf(' ', method_start);
            if (path_start == -1) return false;
            path_start++;
            int path_end = line.IndexOf(' ', path_start);
            if (path_end == -1) return false;

            int status_start = line.IndexOf('"', path_end);
            if (status_start == -1) return false;
            status_start += 2;
            int status_end = line.IndexOf(" ", status_start);
            if (status_end == -1) return false;
            int parse_status;
            if (!Int32.TryParse(line.Substring(status_start, status_end - status_start), out parse_status)) return false;


            entry.Ip = line.Substring(0, ip_end);
            entry.Time = parse_time;
            entry.Method = line.Substring(method_start, method_end - method_start);
            entry.Path = line.Substring(path_start, path_end - path_start);
            entry.Status = parse_status;
            
        }
        catch (Exception ex)
        {
            return false;
        }

        return true;
    }
}
