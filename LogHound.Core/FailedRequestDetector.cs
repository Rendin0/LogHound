namespace LogHound.Core;

public sealed class FailedRequestDetector
{
    public IReadOnlyList<Finding> Detect(IEnumerable<LogEntry> entries, ISet<int> codes,
        int threshold, TimeSpan window)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(threshold, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(window, TimeSpan.Zero);
        if (codes.Count == 0)
        {
            return [];
        }

        var findings = new List<Finding>();
        var groups = entries.Where(entry => codes.Contains(entry.Status))
                            .GroupBy(entry => entry.Ip, entry => entry.Time);

        foreach (var group in groups)
        {
            var times = group.Order().ToArray();
            int left = 0;
            int bestStart = 0;
            int bestCount = 0;

            for (int right = 0; right < times.Length; right++)
            {
                while (times[right] - times[left] > window)
                {
                    left++;
                }

                // При равном числе запросов сохраняем более раннее окно.
                int count = right - left + 1;
                if (count > bestCount)
                {
                    bestCount = count;
                    bestStart = left;
                }
            }

            if (bestCount >= threshold)
            {
                findings.Add(new Finding(group.Key, bestCount, times[bestStart],
                    times[bestStart + bestCount - 1]));
            }
        }

        return findings;
    }
}
