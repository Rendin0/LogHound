using System;
using System.Globalization;

namespace LogHound.Core
{
    public class LogEntry
    {
        public string Ip { get; set; } = string.Empty;
        public DateTimeOffset Time { get; set; }
        public string Method { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public int Status { get; set; }
    }

    public static class LogParser
    {
        private const string DateFormat = "dd/MMM/yyyy:HH:mm:ss zzz";

        public static bool TryParse(string line, out LogEntry entry)
        {
            entry = null!;

            if (string.IsNullOrWhiteSpace(line))
                return false;

            int dashBlockIndex = line.IndexOf(" - - [", StringComparison.Ordinal);
            if (dashBlockIndex <= 0)
                return false;

            string ip = line.Substring(0, dashBlockIndex);
            if (ip.Contains(' '))
                return false;

            int dateStart = dashBlockIndex + 6;
            int dateEnd = line.IndexOf(']', dateStart);
            if (dateEnd <= dateStart)
                return false;

            string rawDate = line.Substring(dateStart, dateEnd - dateStart);
            if (!DateTimeOffset.TryParseExact(
                    rawDate,
                    DateFormat,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTimeOffset time))
            {
                return false;
            }

            if (dateEnd + 2 >= line.Length || line[dateEnd + 1] != ' ' || line[dateEnd + 2] != '"')
                return false;

            int requestStart = dateEnd + 3;
            int requestEnd = line.IndexOf('"', requestStart);
            if (requestEnd <= requestStart)
                return false;

            string request = line.Substring(requestStart, requestEnd - requestStart);
            string[] requestParts = request.Split(' ');
            if (requestParts.Length != 3 ||
                string.IsNullOrEmpty(requestParts[0]) ||
                string.IsNullOrEmpty(requestParts[1]) ||
                string.IsNullOrEmpty(requestParts[2]))
            {
                return false;
            }

            if (requestEnd + 1 >= line.Length || line[requestEnd + 1] != ' ')
                return false;

            string tail = line.Substring(requestEnd + 2);
            string[] tailParts = tail.Split(' ');
            if (tailParts.Length != 2 || string.IsNullOrEmpty(tailParts[1]))
                return false;

            if (tailParts[0].Length != 3 || !int.TryParse(tailParts[0], out int status))
                return false;

            entry = new LogEntry
            {
                Ip = ip,
                Time = time,
                Method = requestParts[0],
                Path = requestParts[1],
                Status = status
            };

            return true;
        }
    }
}
