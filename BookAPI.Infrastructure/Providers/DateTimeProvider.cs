using BookAPI.Domain.Providers;

namespace BookAPI.Infrastructure.Providers;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime Now => DateTime.Now;
}