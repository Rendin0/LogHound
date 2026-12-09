using System;
using LogHound.Core;
using Xunit;

namespace LogHound.Tests
{
    public class LogParserTests
    {
        [Fact]
        public void TryParse_ValidLogLine_ReturnsTrueAndParsesEntry()
        {
            var line = "192.168.1.10 - - [09/Dec/2026:08:53:00 +03:00] \"GET /api/orders HTTP/1.1\" 200 512";
            var expectedTime = new DateTimeOffset(2026, 12, 9, 8, 53, 0, TimeSpan.FromHours(3));

            var isParsed = LogParser.TryParse(line, out var entry);

            Assert.True(isParsed);
            Assert.NotNull(entry);
            Assert.Equal("192.168.1.10", entry.Ip);
            Assert.Equal(expectedTime, entry.Time);
            Assert.Equal("GET", entry.Method);
            Assert.Equal("/api/orders", entry.Path);
            Assert.Equal(200, entry.Status);
        }

        [Fact]
        public void TryParse_EmptyString_ReturnsFalseAndNullEntry()
        {
            var line = string.Empty;

            var isParsed = LogParser.TryParse(line, out var entry);

            Assert.False(isParsed);
            Assert.Null(entry);
        }

        [Fact]
        public void TryParse_ArbitraryText_ReturnsFalseAndNullEntry()
        {
            var line = "Обычный текст, который не является записью веб сервера";

            var isParsed = LogParser.TryParse(line, out var entry);

            Assert.False(isParsed);
            Assert.Null(entry);
        }

        [Fact]
        public void TryParse_TruncatedLogLine_ReturnsFalseAndNullEntry()
        {
            var line = "192.168.1.10 - - [09/Dec/2026:08:53:00 +03:00] \"GET /api/or";

            var isParsed = LogParser.TryParse(line, out var entry);

            Assert.False(isParsed);
            Assert.Null(entry);
        }
    }
}
