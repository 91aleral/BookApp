using BookAPI.Domain.Entities;
using BookAPI.Domain.IRepositories;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace BookAPI.Infrastructure.Caching
{
    public class CachedBookRepository : IBookRepository
    {
        private readonly IBookRepository _innerRepository;
        private readonly IMemoryCache _memoryCache;
        private readonly CacheOptions _cacheOptions;


        private const string AllBooksCacheKey = "books:all";

        public CachedBookRepository(IBookRepository innerRepository, IMemoryCache memoryCache, IOptions<CacheOptions> cacheOptions)
        {
            _innerRepository = innerRepository;
            _memoryCache = memoryCache;
            _cacheOptions = cacheOptions.Value;
        }

        public async Task<IReadOnlyList<BookEntity>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            if (_memoryCache.TryGetValue(AllBooksCacheKey, out IReadOnlyList<BookEntity>? cached) &&
                cached is not null)
            {
                return cached;
            }

            var books = await _innerRepository.GetAllAsync(cancellationToken);

            _memoryCache.Set(
                AllBooksCacheKey,
                books,
                new MemoryCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(_cacheOptions.BooksSlidingExpirationMinutes)
                });

            return books;
        }

        public async Task<BookEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _innerRepository.GetByIdAsync(id, cancellationToken);
        }

        public async Task<BookEntity> AddAsync(BookEntity book, CancellationToken cancellationToken = default)
        {
            var created = await _innerRepository.AddAsync(book, cancellationToken);
            _memoryCache.Remove(AllBooksCacheKey);
            return created;
        }

        public async Task<bool> UpdateAsync(BookEntity book, CancellationToken cancellationToken = default)
        {
            var updated = await _innerRepository.UpdateAsync(book, cancellationToken);
            if (updated)
                _memoryCache.Remove(AllBooksCacheKey);

            return updated;
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var deleted = await _innerRepository.DeleteAsync(id, cancellationToken);
            if (deleted)
                _memoryCache.Remove(AllBooksCacheKey);

            return deleted;
        }
    }
}
