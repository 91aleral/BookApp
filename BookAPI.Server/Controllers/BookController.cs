using BookAPI.Application.Interfaces;
using BookAPI.Server.Contracts.Books;
using Microsoft.AspNetCore.Mvc;

namespace BookAPI.Server.Controllers;

[Route("api/books")]
public class BookController : BaseController
{
    private readonly IBookService _bookService;
    private readonly ILogger<BookController> _logger;
    public BookController(IBookService bookService, ILogger<BookController> logger)
    {
        _bookService = bookService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting all books");

        var result = await _bookService.GetAllBooksAsync(cancellationToken);

        if (!result.IsSuccess)
            _logger.LogWarning("Failed to get books: {ErrorType} {ErrorMessage}", result.ErrorType, result.ErrorMessage);

        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting book with ID: {BookId}", id);

        var result = await _bookService.GetBookByIdAsync(id, cancellationToken);

        if (!result.IsSuccess)
            _logger.LogWarning("Failed to get book with ID {BookId}: {ErrorType} {ErrorMessage}", id, result.ErrorType, result.ErrorMessage);

        return HandleResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBookRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating book with Title: {Title}", request.Title);

        var result = await _bookService.CreateBookAsync(request.ToCreateModel(), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Failed to create book with Title {Title}: {ErrorType} {ErrorMessage}", request.Title, result.ErrorType, result.ErrorMessage);
            return HandleResult(result);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateBookRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Updating book with ID: {BookId}", id);

        var result = await _bookService.UpdateBookAsync(request.ToUpdateModel(id), cancellationToken);

        if (!result.IsSuccess)
            _logger.LogWarning("Failed to update book with ID {BookId}: {ErrorType} {ErrorMessage}", id, result.ErrorType, result.ErrorMessage);

        return HandleResult(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deleting book with ID: {BookId}", id);

        var result = await _bookService.DeleteBookAsync(id, cancellationToken);

        if (!result.IsSuccess)
            _logger.LogWarning("Failed to delete book with ID {BookId}: {ErrorType} {ErrorMessage}", id, result.ErrorType, result.ErrorMessage);

        return HandleResult(result);
    }
}