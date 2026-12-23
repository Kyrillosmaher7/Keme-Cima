namespace EyeScenceApp.Application.Common.Caching;

public static class CachePolicies
{
    public static readonly TimeSpan Short = TimeSpan.FromMinutes(2);

    public static readonly TimeSpan Medium = TimeSpan.FromMinutes(10);

    public static readonly TimeSpan Long = TimeSpan.FromHours(1);

    public static readonly TimeSpan VeryLong = TimeSpan.FromHours(6);
}