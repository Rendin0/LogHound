namespace LogHound.Core;

public sealed class Finding(string ip, int count, DateTimeOffset first, DateTimeOffset last)
{
    public readonly string Ip = ip;
    public readonly int Count = count;
    public readonly DateTimeOffset First = first;
    public readonly DateTimeOffset Last = last;
}
