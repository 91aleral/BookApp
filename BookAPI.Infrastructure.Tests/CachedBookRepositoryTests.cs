using BookAPI.Domain.Entities;
using BookAPI.Domain.IRepositories;
using BookAPI.Infrastructure.Caching;
using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Moq;

namespace BookAPI.Infrastructure.Tests;

[TestClass]
public class CachedBookRepositoryTests
{
    private Mock<IBookRepository> _innerRepository = null!;
    private IMemoryCache _memoryCache = null!;
    private CachedBookRepository _cachedBookRepository = null!;

    [TestInitialize]
    public void Setup()
    {
        _innerRepository = new Mock<IBookRepository>();
        _memoryCache = new MemoryCache(new MemoryCacheOptions());

        _cachedBookRepository = new CachedBookRepository(
            _innerRepository.Object,
            _memoryCache,
            Options.Create(new CacheOptions { BooksSlidingExpirationMinutes = 15 }));
    }

    [TestCleanup]
    public void Cleanup()
    {
        _memoryCache.Dispose();
    }

    [TestMethod]
    public async Task GetAllAsync_ShouldUseCache_OnSecondCall()
    {
        var books = new List<BookEntity>
        {
            CreateBookEntity(Guid.NewGuid(), "Book A", "Author A", new DateOnly(2020, 1, 1))
        };

        _innerRepository
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(books);

        var first = await _cachedBookRepository.GetAllAsync();
        var second = await _cachedBookRepository.GetAllAsync();

        first.Should().BeEquivalentTo(books);
        second.Should().BeEquivalentTo(books);

        _innerRepository.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task AddAsync_ShouldInvalidateCache()
    {
        var initial = new List<BookEntity>
        {
            CreateBookEntity(Guid.NewGuid(), "Book A", "Author A", new DateOnly(2020, 1, 1))
        };
        var afterAdd = new List<BookEntity>
        {
            CreateBookEntity(Guid.NewGuid(), "Book A", "Author A", new DateOnly(2020, 1, 1)),
            CreateBookEntity(Guid.NewGuid(), "Book B", "Author B", new DateOnly(2021, 1, 1))
        };

        _innerRepository
            .SetupSequence(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(initial)
            .ReturnsAsync(afterAdd);

        var toAdd = CreateBookEntity(Guid.NewGuid(), "Book B", "Author B", new DateOnly(2021, 1, 1));
        _innerRepository
            .Setup(x => x.AddAsync(It.IsAny<BookEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(toAdd);

        await _cachedBookRepository.GetAllAsync();
        await _cachedBookRepository.AddAsync(toAdd);

        var result = await _cachedBookRepository.GetAllAsync();

        result.Should().BeEquivalentTo(afterAdd);
        _innerRepository.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [TestMethod]
    public async Task UpdateAsync_ShouldInvalidateCache_WhenUpdateSucceeds()
    {
        var initial = new List<BookEntity> { CreateBookEntity(Guid.NewGuid(), "Old", "Author", new DateOnly(2020, 1, 1)) };
        var afterUpdate = new List<BookEntity> { CreateBookEntity(Guid.NewGuid(), "New", "Author", new DateOnly(2020, 1, 1)) };

        _innerRepository
            .SetupSequence(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(initial)
            .ReturnsAsync(afterUpdate);

        _innerRepository
            .Setup(x => x.UpdateAsync(It.IsAny<BookEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await _cachedBookRepository.GetAllAsync();
        await _cachedBookRepository.UpdateAsync(CreateBookEntity(Guid.NewGuid(), "New", "Author", new DateOnly(2020, 1, 1)));

        var result = await _cachedBookRepository.GetAllAsync();

        result.Should().BeEquivalentTo(afterUpdate);
        _innerRepository.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [TestMethod]
    public async Task UpdateAsync_ShouldNotInvalidateCache_WhenUpdateFails()
    {
        var initial = new List<BookEntity> { CreateBookEntity(Guid.NewGuid(), "Book A", "Author A", new DateOnly(2020, 1, 1)) };

        _innerRepository
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(initial);

        _innerRepository
            .Setup(x => x.UpdateAsync(It.IsAny<BookEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        await _cachedBookRepository.GetAllAsync();
        await _cachedBookRepository.UpdateAsync(CreateBookEntity(Guid.NewGuid(), "Book A", "Author A", new DateOnly(2020, 1, 1)));

        var result = await _cachedBookRepository.GetAllAsync();

        result.Should().BeEquivalentTo(initial);
        _innerRepository.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task DeleteAsync_ShouldInvalidateCache_WhenDeleteSucceeds()
    {
        var id = Guid.NewGuid();
        var initial = new List<BookEntity> { CreateBookEntity(id, "Book A", "Author A", new DateOnly(2020, 1, 1)) };
        var afterDelete = new List<BookEntity>();

        _innerRepository
            .SetupSequence(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(initial)
            .ReturnsAsync(afterDelete);

        _innerRepository
            .Setup(x => x.DeleteAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await _cachedBookRepository.GetAllAsync();
        await _cachedBookRepository.DeleteAsync(id);

        var result = await _cachedBookRepository.GetAllAsync();

        result.Should().BeEmpty();
        _innerRepository.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    private static BookEntity CreateBookEntity(Guid id, string title, string author, DateOnly publishDate)
    {
        var entity = new BookEntity(title, author, publishDate, DateOnly.FromDateTime(DateTime.UtcNow).AddYears(20));

        typeof(BookEntity)
            .GetProperty(nameof(BookEntity.Id))!
            .SetValue(entity, id);

        return entity;
    }
}
