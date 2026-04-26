using BookAPI.Application.Common;
using BookAPI.Application.Models;

namespace BookAPI.Application.Interfaces;

public interface IBookService
{
    Task<Result<IReadOnlyList<Book>>> GetAllBooksAsync(CancellationToken cancellationToken = default);
    Task<Result<Book>> GetBookByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<Book>> CreateBookAsync(Book book, CancellationToken cancellationToken = default);
    Task<Result> UpdateBookAsync(Book book, CancellationToken cancellationToken = default);
    Task<Result> DeleteBookAsync(Guid id, CancellationToken cancellationToken = default);
}

