using BookAPI.Application.Common;
using BookAPI.Application.Interfaces;
using BookAPI.Application.Models;
using BookAPI.Server.Contracts.Books;
using BookAPI.Server.Controllers;
using BookAPI.Testing.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookAPI.Server.Tests;

[TestClass]
public class BookControllerTests
{
    private Mock<IBookService> _bookService = null!;
    private Mock<ILogger<BookController>> _logger = null!;
    private BookController _controller = null!;

    [TestInitialize]
    public void TestInit()
    {
        _bookService = new Mock<IBookService>();
        _logger = new Mock<ILogger<BookController>>();
        _controller = new BookController(_bookService.Object, _logger.Object);
    }

    [TestMethod]
    public async Task GetAll_ShouldReturnOk_WhenServiceReturnsSuccess()
    {
        var books = new List<Book>
        {
            new(Guid.NewGuid(), "Book A", "Author 1", new DateOnly(2008, 8, 1)),
            new(Guid.NewGuid(), "Book B", "Author 2", new DateOnly(2003, 8, 30))
        };

        _bookService.Setup(x => x.GetAllBooksAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<Book>>.Success(books));

        var result = await _controller.GetAll(CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>().Which.Value.Should().BeEquivalentTo(books, o => o.WithStrictOrdering());

        _bookService.Verify(x => x.GetAllBooksAsync(It.IsAny<CancellationToken>()), Times.Once);
        _logger.VerifyLog(LogLevel.Warning, Times.Never());
    }

    [TestMethod]
    public async Task GetAll_ShouldReturnBadRequest_WhenServiceReturnsValidationError()
    {
        _bookService.Setup(x => x.GetAllBooksAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<Book>>.Invalid("invalid"));

        var result = await _controller.GetAll(CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();

        _bookService.Verify(x => x.GetAllBooksAsync(It.IsAny<CancellationToken>()), Times.Once);
        _logger.VerifyLog(LogLevel.Warning, Times.Once());
    }

    [TestMethod]
    public async Task GetById_ShouldReturnOk_WhenBookExists()
    {
        var id = Guid.NewGuid();
        var book = new Book(id, "Book 1", "Author 1", new DateOnly(1999, 7, 8));

        _bookService.Setup(x => x.GetBookByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Book>.Success(book));

        var result = await _controller.GetById(id, CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(book);

        _bookService.Verify(x => x.GetBookByIdAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        _logger.VerifyLog(LogLevel.Warning, Times.Never());
    }

    [TestMethod]
    public async Task GetById_ShouldReturnNotFound_WhenBookDoesNotExist()
    {
        var id = Guid.NewGuid();

        _bookService.Setup(x => x.GetBookByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Book>.NotFound(nameof(Book), id));

        var result = await _controller.GetById(id, CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();

        _bookService.Verify(x => x.GetBookByIdAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        _logger.VerifyLog(LogLevel.Warning, Times.Once());
    }

    [TestMethod]
    public async Task Create_ShouldReturnCreatedAtAction_WhenServiceReturnsSuccess()
    {
        var request = new CreateBookRequest("Book 1", "Author 1", new DateOnly(2017, 9, 20));
        var created = new Book(Guid.NewGuid(), request.Title, request.Author, request.PublishDate);

        _bookService.Setup(x => x.CreateBookAsync(It.IsAny<Book>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Book>.Success(created));

        var result = await _controller.Create(request, CancellationToken.None);

        var createdAt = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdAt.ActionName.Should().Be(nameof(BookController.GetById));
        createdAt.Value.Should().BeEquivalentTo(created);
        createdAt.RouteValues!["id"].Should().Be(created.Id);

        _bookService.Verify(
            x => x.CreateBookAsync(
                It.Is<Book>(b => b.Title == request.Title && b.Author == request.Author && b.PublishDate == request.PublishDate),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _logger.VerifyLog(LogLevel.Warning, Times.Never());
    }

    [TestMethod]
    public async Task Create_ShouldReturnBadRequest_WhenServiceReturnsValidationError()
    {
        var request = new CreateBookRequest("Bad", "Author", new DateOnly(2099, 1, 1));

        _bookService.Setup(x => x.CreateBookAsync(It.IsAny<Book>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Book>.Invalid("invalid"));

        var result = await _controller.Create(request, CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();

        _bookService.Verify(
            x => x.CreateBookAsync(
                It.Is<Book>(b => b.Title == request.Title &&
                                 b.Author == request.Author &&
                                 b.PublishDate == request.PublishDate),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _logger.VerifyLog(LogLevel.Warning, Times.Once());
    }

    [TestMethod]
    public async Task Update_ShouldReturnNoContent_WhenServiceReturnsSuccess()
    {
        var id = Guid.NewGuid();
        var request = new UpdateBookRequest("Updated", "Author", new DateOnly(2020, 1, 1));

        _bookService.Setup(x => x.UpdateBookAsync(It.IsAny<Book>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());

        var result = await _controller.Update(id, request, CancellationToken.None);

        result.Should().BeOfType<NoContentResult>();

        _bookService.Verify(
            x => x.UpdateBookAsync(
                It.Is<Book>(b => b.Id == id && b.Title == request.Title && b.Author == request.Author && b.PublishDate == request.PublishDate),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _logger.VerifyLog(LogLevel.Warning, Times.Never());
    }

    [TestMethod]
    public async Task Update_ShouldReturnConflict_WhenServiceReturnsConflict()
    {
        var id = Guid.NewGuid();
        var request = new UpdateBookRequest("Updated", "Author", new DateOnly(2020, 1, 1));

        _bookService.Setup(x => x.UpdateBookAsync(It.IsAny<Book>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Conflict());

        var result = await _controller.Update(id, request, CancellationToken.None);

        result.Should().BeOfType<ConflictObjectResult>();

        _bookService.Verify(
            x => x.UpdateBookAsync(
                It.Is<Book>(b => b.Id == id &&
                             b.Title == request.Title &&
                             b.Author == request.Author &&
                             b.PublishDate == request.PublishDate),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _logger.VerifyLog(LogLevel.Warning, Times.Once());
    }

    [TestMethod]
    public async Task Delete_ShouldReturnNoContent_WhenServiceReturnsSuccess()
    {
        var id = Guid.NewGuid();

        _bookService.Setup(x => x.DeleteBookAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());

        var result = await _controller.Delete(id, CancellationToken.None);

        result.Should().BeOfType<NoContentResult>();
        _bookService.Verify(x => x.DeleteBookAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        _logger.VerifyLog(LogLevel.Warning, Times.Never());
    }

    [TestMethod]
    public async Task Delete_ShouldReturnServerError_WhenServiceReturnsFailure()
    {
        var id = Guid.NewGuid();

        _bookService.Setup(x => x.DeleteBookAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure("fail", ErrorType.Failure));

        var result = await _controller.Delete(id, CancellationToken.None);

        var objectResult = result.Should().BeOfType<ObjectResult>().Subject;
        objectResult.StatusCode.Should().Be(500);
        _bookService.Verify(x => x.DeleteBookAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        _logger.VerifyLog(LogLevel.Warning, Times.Once());
    }

    [TestMethod]
    public async Task Delete_ShouldReturnNotFound_WhenBookDoesNotExist()
    {
        var id = Guid.NewGuid();

        _bookService.Setup(x => x.DeleteBookAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.NotFound(nameof(Book), id));

        var result = await _controller.Delete(id, CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
        _bookService.Verify(x => x.DeleteBookAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        _logger.VerifyLog(LogLevel.Warning, Times.Once());
    }
}
