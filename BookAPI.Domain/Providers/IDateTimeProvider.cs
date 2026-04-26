namespace BookAPI.Domain.Providers
{
    public interface IDateTimeProvider
    {
        DateTime Now { get; }
        DateOnly Today => DateOnly.FromDateTime(Now);
    }
}
