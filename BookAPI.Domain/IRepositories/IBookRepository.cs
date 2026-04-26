using BookAPI.Domain.Entities;

namespace BookAPI.Domain.IRepositories;

public interface IBookRepository
{
    Task<IReadOnlyList<BookEntity>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<BookEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<BookEntity> AddAsync(BookEntity book, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(BookEntity book, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

}