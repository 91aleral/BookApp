namespace BookAPI.Infrastructure.Caching;

public sealed class CacheOptions
{
    public int BooksSlidingExpirationMinutes { get; set; } = 10;
}