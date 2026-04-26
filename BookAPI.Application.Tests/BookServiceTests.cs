using BookAPI.Application.Common;
using BookAPI.Application.Models;
using BookAPI.Application.Services;
using BookAPI.Domain.Entities;
using BookAPI.Domain.IRepositories;
using BookAPI.Domain.Providers;
using BookAPI.Testing.Extensions;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookAPI.Application.Tests;

[TestClass]
public class BookServiceTests
{
    private readonly DateTime _fixedNow = new(2026, 01, 01, 10, 00, 00);

    private Mock<IBookRepository> _bookRepository = null!;
    private Mock<IDateTimeProvider> _dateTimeProvider = null!;
    private Mock<ILogger<BookService>> _logger = null!;
    private BookService bookService = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _bookRepository = new Mock<IBookRepository>();
        _dateTimeProvider = new Mock<IDateTimeProvider>();
        _logger = new Mock<ILogger<BookService>>();

        _dateTimeProvider.Setup(x => x.Now).Returns(_fixedNow);

        bookService = new BookService(_bookRepository.Object, _dateTimeProvider.Object, _logger.Object);
    }

    [TestMethod]
    public async Task GetAllBooksAsync_ShouldReturnMappedBooks_WhenRepositoryReturnsBooks()
    {
        var first = CreateBookEntity(Guid.NewGuid(), "Book A", "Author 1", new DateOnly(1997, 6, 26));
        var second = CreateBookEntity(Guid.NewGuid(), "Book B", "Author 2", new DateOnly(1954, 7, 29));

        _bookRepository
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BookEntity> { first, second });

        var result = await bookService.GetAllBooksAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();

        var expected = new[]
        {
            new Book(first.Id, first.Title, first.Author, first.PublishDate),
            new Book(second.Id, second.Title, second.Author, second.PublishDate)
        };

        result.Value.Should().BeEquivalentTo(expected);

        _bookRepository.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
        _logger.VerifyLog(LogLevel.Warning, Times.Never());
    }

    [TestMethod]
    public async Task GetBookByIdAsync_ShouldReturnNotFound_WhenBookDoesNotExist()
    {
        var id = Guid.NewGuid();

        _bookRepository
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((BookEntity?)null);

        var result = await bookService.GetBookByIdAsync(id);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ErrorType.NotFound);
        result.ErrorMessage.Should().Contain(id.ToString());

        _bookRepository.Verify(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        _logger.VerifyLog(LogLevel.Warning, Times.Once());
    }

    [TestMethod]
    public async Task CreateBookAsync_ShouldReturnSuccess_WhenBookIsValid()
    {
        var id = Guid.NewGuid();
        var model = new Book(Guid.Empty, "Book", "Author", new DateOnly(1998, 7, 2));
        var savedEntity = CreateBookEntity(id, model.Title, model.Author, model.PublishDate);

        _bookRepository
            .Setup(x => x.AddAsync(It.IsAny<BookEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(savedEntity);

        var result = await bookService.CreateBookAsync(model);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Id.Should().Be(id);
        result.Value.Title.Should().Be(model.Title);
        result.Value.Author.Should().Be(model.Author);
        result.Value.PublishDate.Should().Be(model.PublishDate);

        _bookRepository.Verify(
            x => x.AddAsync(
                It.Is<BookEntity>(b => b.Title == model.Title && b.Author == model.Author && b.PublishDate == model.PublishDate),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _logger.VerifyLog(LogLevel.Warning, Times.Never());
    }

    [TestMethod]
    public async Task CreateBookAsync_ShouldReturnValidation_WhenPublishDateExceedsAllowedWindow()
    {
        var invalidDate = DateOnly.FromDateTime(_fixedNow).AddMonths(4);
        var model = new Book(Guid.Empty, "Future book", "Author", invalidDate);

        var result = await bookService.CreateBookAsync(model);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ErrorType.Validation);

        _bookRepository.Verify(x => x.AddAsync(It.IsAny<BookEntity>(), It.IsAny<CancellationToken>()), Times.Never);
        _logger.VerifyLog(LogLevel.Warning, Times.Once());
    }

    [TestMethod]
    public async Task UpdateBookAsync_ShouldReturnNotFound_WhenBookDoesNotExist()
    {
        var id = Guid.NewGuid();
        var model = new Book(id, "Book", "Author", DateOnly.FromDateTime(_fixedNow));

        _bookRepository
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((BookEntity?)null);

        var result = await bookService.UpdateBookAsync(model);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ErrorType.NotFound);

        _bookRepository.Verify(x => x.UpdateAsync(It.IsAny<BookEntity>(), It.IsAny<CancellationToken>()), Times.Never);
        _logger.VerifyLog(LogLevel.Warning, Times.Once());
    }

    [TestMethod]
    public async Task UpdateBookAsync_ShouldReturnConflict_WhenRepositoryUpdateFails()
    {
        var id = Guid.NewGuid();
        var existing = CreateBookEntity(id, "Book 1", "Author 1", DateOnly.FromDateTime(_fixedNow));
        var model = new Book(id, "Book 2", "Author 2", DateOnly.FromDateTime(_fixedNow));

        _bookRepository
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        _bookRepository
            .Setup(x => x.UpdateAsync(existing, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await bookService.UpdateBookAsync(model);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ErrorType.Conflict);

        _bookRepository.Verify(x => x.UpdateAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
        _logger.VerifyLog(LogLevel.Warning, Times.Once());
    }

    [TestMethod]
    public async Task UpdateBookAsync_ShouldReturnValidation_WhenUpdatedDataIsInvalid()
    {
        var id = Guid.NewGuid();
        var existing = CreateBookEntity(id, "Book A", "Author 1", DateOnly.FromDateTime(_fixedNow));
        var invalidDate = DateOnly.FromDateTime(_fixedNow).AddMonths(4);
        var model = new Book(id, "Book B", "Author 2", invalidDate);

        _bookRepository
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        var result = await bookService.UpdateBookAsync(model);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ErrorType.Validation);

        _bookRepository.Verify(x => x.UpdateAsync(It.IsAny<BookEntity>(), It.IsAny<CancellationToken>()), Times.Never);
        _logger.VerifyLog(LogLevel.Warning, Times.Once());
    }

    [TestMethod]
    public async Task DeleteBookAsync_ShouldReturnSuccess_WhenDeleteSucceeds()
    {
        var id = Guid.NewGuid();
        var existing = CreateBookEntity(id, "Book A", "Author 1", DateOnly.FromDateTime(_fixedNow));

        _bookRepository
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        _bookRepository
            .Setup(x => x.DeleteAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await bookService.DeleteBookAsync(id);

        result.IsSuccess.Should().BeTrue();
        result.ErrorType.Should().Be(ErrorType.None);

        _bookRepository.Verify(x => x.DeleteAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        _logger.VerifyLog(LogLevel.Warning, Times.Never());
    }

    [TestMethod]
    public async Task DeleteBookAsync_ShouldReturnFailure_WhenRepositoryDeleteReturnsFalse()
    {
        var id = Guid.NewGuid();
        var existing = CreateBookEntity(id, "Book A", "Author 1", DateOnly.FromDateTime(_fixedNow));

        _bookRepository
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        _bookRepository
            .Setup(x => x.DeleteAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await bookService.DeleteBookAsync(id);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ErrorType.Failure);
        _logger.VerifyLog(LogLevel.Warning, Times.Once());
    }

    [TestMethod]
    public async Task DeleteBookAsync_ShouldReturnNotFound_WhenBookDoesNotExist()
    {
        var id = Guid.NewGuid();

        _bookRepository
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((BookEntity?)null);

        var result = await bookService.DeleteBookAsync(id);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ErrorType.NotFound);

        _bookRepository.Verify(x => x.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        _logger.VerifyLog(LogLevel.Warning, Times.Once());
    }

    private static BookEntity CreateBookEntity(Guid id, string title, string author, DateOnly publishDate)
    {
        var entity = new BookEntity(title, author, publishDate, publishDate.AddYears(10));

        typeof(BookEntity)
            .GetProperty(nameof(BookEntity.Id))!
            .SetValue(entity, id);

        return entity;
    }
}

