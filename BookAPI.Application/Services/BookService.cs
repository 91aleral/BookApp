using BookAPI.Application.Common;
using BookAPI.Application.Interfaces;
using BookAPI.Application.Models;
using BookAPI.Domain.Entities;
using BookAPI.Domain.Exceptions;
using BookAPI.Domain.IRepositories;
using BookAPI.Domain.Providers;
using Microsoft.Extensions.Logging;

namespace BookAPI.Application.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ILogger<BookService> _logger;

    public BookService(IBookRepository bookRepository, IDateTimeProvider dateTimeProvider, ILogger<BookService> logger)
    {
        _bookRepository = bookRepository;
        _dateTimeProvider = dateTimeProvider;
        _logger = logger;
    }

    private DateOnly MaxAllowedPublishDate => DateOnly.FromDateTime(_dateTimeProvider.Now).AddMonths(3);


    public async Task<Result<IReadOnlyList<Book>>> GetAllBooksAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("BookService: fetching all books.");

        var books = await _bookRepository.GetAllAsync(cancellationToken);

        _logger.LogInformation("BookService: fetched {Count} books.", books.Count);

        return Result<IReadOnlyList<Book>>.Success(books.Select(b => new Book(
            b.Id,
            b.Title,
            b.Author,
            b.PublishDate
        )).ToList());
    }

    public async Task<Result<Book>> GetBookByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("BookService:  fetching book by id {BookId}.", id);
        var book = await _bookRepository.GetByIdAsync(id, cancellationToken);

        if (book is null)
        {
            _logger.LogWarning("BookService: book with id {BookId} was not found.", id);
            return Result<Book>.NotFound(nameof(Book), id);
        }

        _logger.LogInformation("BookService: book with id {BookId} was found.", id);
        return Result<Book>.Success(new Book(
            book.Id,
            book.Title,
            book.Author,
            book.PublishDate
        ));
    }

    public async Task<Result<Book>> CreateBookAsync(Book book, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("BookService: creating book {Title} by {Author} with publish date {PublishDate}.", book.Title, book.Author, book.PublishDate);

        try
        {
            var entity = new BookEntity(book.Title, book.Author, book.PublishDate, MaxAllowedPublishDate);

            var savedBook = await _bookRepository.AddAsync(entity, cancellationToken);

            _logger.LogInformation("BookService: created book with id {BookId}.", savedBook.Id);

            return Result<Book>.Success(new Book(savedBook.Id, savedBook.Title, savedBook.Author, savedBook.PublishDate));
        }
        catch (DomainValidationException ex)
        {
            _logger.LogWarning(ex, "BookService: validation failed while creating book {Title}. Error: {ErrorMessage}", book.Title, ex.Message);
            return Result<Book>.Invalid(ex.Message);
        }
    }

    public async Task<Result> UpdateBookAsync(Book book, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("BookService: updating book with id {BookId}.", book.Id);

        var entity = await _bookRepository.GetByIdAsync(book.Id, cancellationToken);

        if (entity is null)
        {
            _logger.LogWarning("BookService: update failed. book with id {BookId} was not found.", book.Id);
            return Result.NotFound(nameof(Book), book.Id);
        }

        try
        {
            entity.UpdateDetails(book.Title, book.Author, book.PublishDate, MaxAllowedPublishDate);

            var success = await _bookRepository.UpdateAsync(entity, cancellationToken);

            if (!success)
            {
                _logger.LogWarning("BookService: update conflict for book id {BookId}.", book.Id);
                return Result.Conflict();
            }

            _logger.LogInformation("BookService: successfully updated book with id {BookId}.", book.Id);
            return Result.Success();
        }
        catch (DomainValidationException ex)
        {
            _logger.LogWarning(ex, "BookService: validation failed while updating book {BookId}. Error: {ErrorMessage}", book.Id, ex.Message);
            return Result.Invalid(ex.Message);
        }
    }

    public async Task<Result> DeleteBookAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("BookService: deleting book with id {BookId}.", id);
        var book = await _bookRepository.GetByIdAsync(id, cancellationToken);

        if (book is null)
        {
            _logger.LogWarning("BookService: delete failed. Book with id {BookId} was not found.", id);
            return Result.NotFound(nameof(Book), id);
        }

        var deleted = await _bookRepository.DeleteAsync(book.Id, cancellationToken);

        if (!deleted)
        {
            _logger.LogWarning("BookService: delete failed for book with id {BookId}.", id);
            return Result.Failure();
        }

        _logger.LogInformation("BookService: successfully deleted book with id {BookId}.", id);
        return Result.Success();
    }
}


