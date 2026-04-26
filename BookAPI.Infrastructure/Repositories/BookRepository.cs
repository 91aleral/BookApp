using BookAPI.Domain.Entities;
using BookAPI.Domain.IRepositories;
using BookAPI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookAPI.Infrastructure.Repositories;

public sealed class BookRepository(AppDbContext db) : IBookRepository
{
    public async Task<IReadOnlyList<BookEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await db.Books
            .AsNoTracking()
            .OrderBy(x => x.Title)
            .ToListAsync(cancellationToken);
    }

    public async Task<BookEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await db.Books
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<BookEntity> AddAsync(BookEntity book, CancellationToken cancellationToken = default)
    {
        await db.Books.AddAsync(book, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        return book;
    }

    public async Task<bool> UpdateAsync(BookEntity book, CancellationToken cancellationToken = default)
    {
        db.Books.Update(book);
        var affectedRows = await db.SaveChangesAsync(cancellationToken);
        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var book = await db.Books.FindAsync(new object[] { id }, cancellationToken);
        if (book != null)
        {
            db.Books.Remove(book);
            var affectedRows = await db.SaveChangesAsync(cancellationToken);
            return affectedRows > 0;
        }
        return false;
    }
}
