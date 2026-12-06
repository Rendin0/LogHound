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
            if (ip_end <= 0) return false;

            const string after_ip = " - - [";
            if (line.IndexOf(after_ip, ip_end, StringComparison.Ordinal) != ip_end) return false;

            int date_start = ip_end + after_ip.Length;
            int date_end = line.IndexOf(']', date_start);
            if (date_end == -1) return false;

            string date = line.Substring(date_start, date_end - date_start);
            if (date.Length >= 5)
            {
                int offset_start = date.Length - 5;
                if ((date[offset_start] == '+' || date[offset_start] == '-') &&
                    Char.IsDigit(date[offset_start + 1]) &&
                    Char.IsDigit(date[offset_start + 2]) &&
                    Char.IsDigit(date[offset_start + 3]) &&
                    Char.IsDigit(date[offset_start + 4]) &&
                    date[offset_start + 2] != ':')
                {
                    date = date.Insert(offset_start + 3, ":");
                }
            }

            DateTimeOffset parse_time;
            if (!DateTimeOffset.TryParseExact(date, "dd/MMM/yyyy:HH:mm:ss zzz", CultureInfo.InvariantCulture, DateTimeStyles.None, out parse_time)) return false;

            int req_open = line.IndexOf('"', date_end + 1);
            if (req_open == -1 || line.Substring(date_end + 1, req_open - (date_end + 1)) != " ") return false;

            int req_close = line.IndexOf('"', req_open + 1);
            if (req_close == -1) return false;

            string request = line.Substring(req_open + 1, req_close - req_open - 1);
            string[] req_parts = request.Split(' ');
            if (req_parts.Length != 3 ||
                String.IsNullOrWhiteSpace(req_parts[0]) ||
                String.IsNullOrWhiteSpace(req_parts[1]) ||
                String.IsNullOrWhiteSpace(req_parts[2])) return false;

            int status_start = req_close + 2;
            if (status_start >= line.Length || line[req_close + 1] != ' ') return false;

            int status_end = line.IndexOf(' ', status_start);
            if (status_end == -1) return false;

            int parse_status;
            if (!Int32.TryParse(line.Substring(status_start, status_end - status_start), out parse_status)) return false;
            if (parse_status < 100 || parse_status > 599) return false;

            string size_part = line.Substring(status_end + 1).Trim();
            if (String.IsNullOrEmpty(size_part)) return false;
            if (size_part != "-" && (!Int64.TryParse(size_part, out long size) || size < 0)) return false;

            entry.Ip = line.Substring(0, ip_end);
            entry.Time = parse_time;
            entry.Method = req_parts[0];
            entry.Path = req_parts[1];
            entry.Status = parse_status;
        }
        catch (Exception)
        {
            entry = new LogEntry();
            return false;
        }

        return true;
    }
}
