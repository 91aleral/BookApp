using BookAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookAPI.Infrastructure.Persistence.Seeding;

public static class BookDbSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (await dbContext.Books.AnyAsync(cancellationToken))
            return;

        var maxAllowedPublishDate = DateOnly.FromDateTime(DateTime.UtcNow).AddMonths(3);

        var books = new[]
        {
            new BookEntity("The Ghost in the Compiler", "Linus Micro", new DateOnly(2022, 10, 31), maxAllowedPublishDate),
            new BookEntity("Recursion for People Who Already Know Recursion", "Ouro Boros", new DateOnly(2018, 2, 2), maxAllowedPublishDate),
            new BookEntity("The Art of Deleting Code", "Minimalist Mike", new DateOnly(2025, 1, 15), maxAllowedPublishDate),
            new BookEntity("Beyond the Infinite Loop", "C. Plusplus", new DateOnly(1985, 6, 12), maxAllowedPublishDate),
            new BookEntity("Legacy Code: A Love Story", "Cobol Jenkins", new DateOnly(1994, 11, 4), maxAllowedPublishDate),
            new BookEntity("Microservices for Macropophobes", "Docker Swarm", new DateOnly(2016, 8, 20), maxAllowedPublishDate),
            new BookEntity("The Silent Stack Trace", "Null Pointer", new DateOnly(2023, 4, 1), maxAllowedPublishDate),
            new BookEntity("Git Good or Git Out", "Commit Message", new DateOnly(2019, 12, 25), maxAllowedPublishDate),
            new BookEntity("The Binary Ocean", "Deep Byte", new DateOnly(2012, 7, 7), maxAllowedPublishDate),
            new BookEntity("Syntax Sugar and Digital Salt", "Ruby Rails", new DateOnly(2014, 5, 30), maxAllowedPublishDate),
            new BookEntity("Architecture of Clouds", "Nimbus Stratus", new DateOnly(2021, 3, 14), maxAllowedPublishDate),
            new BookEntity("Algorithms for the Anxious", "Big O. Notation", new DateOnly(2017, 9, 18), maxAllowedPublishDate),
            new BookEntity("Responsive Desires: A Web Saga", "Flex Box", new DateOnly(2020, 11, 11), maxAllowedPublishDate),
            new BookEntity("To Kill a Mocking Service", "Integration Test", new DateOnly(2024, 6, 6), maxAllowedPublishDate),
            new BookEntity("CSS is Awesome (And Other Lies)", "Box Sizing", new DateOnly(2015, 1, 1), maxAllowedPublishDate)
        };

        await dbContext.Books.AddRangeAsync(books, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}