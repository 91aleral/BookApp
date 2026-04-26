using static BookAPI.Domain.Exceptions.DomainValidationException;

namespace BookAPI.Domain.Entities
{
    public class BookEntity
    {
        private const int MaxTitleLength = 150;
        private const int MaxAuthorLength = 100;

        public Guid Id { get; private set; }
        public string Title { get; private set; } = null!;
        public string Author { get; private set; } = null!;
        public DateOnly PublishDate { get; private set; }

        private BookEntity() { }

        public BookEntity(string title, string author, DateOnly publishDate, DateOnly maxAllowedPublishDate)
        {
            SetTitle(title);
            SetAuthor(author);
            SetPublishDate(publishDate, maxAllowedPublishDate);
        }

        public void UpdateDetails(string title, string author, DateOnly publishDate, DateOnly maxAllowedPublishDate)
        {
            SetTitle(title);
            SetAuthor(author);
            SetPublishDate(publishDate, maxAllowedPublishDate);
        }

        public void SetTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new RequiredValueException(nameof(BookEntity), nameof(Title));

            title = title.Trim();

            if (title.Length > MaxTitleLength)
                throw new MaxLengthException(nameof(BookEntity), nameof(Title), MaxTitleLength, title.Length);

            Title = title;
        }

        public void SetAuthor(string author)
        {
            if (string.IsNullOrWhiteSpace(author))
                throw new RequiredValueException(nameof(BookEntity), nameof(Author));

            author = author.Trim();

            if (author.Length > MaxAuthorLength)
                throw new MaxLengthException(nameof(BookEntity), nameof(Author), MaxAuthorLength, author.Length);

            Author = author;
        }

        public void SetPublishDate(DateOnly publishDate, DateOnly maxAllowedPublishDate)
        {
            if (publishDate == default || publishDate > maxAllowedPublishDate)
                throw new InvalidDateException(nameof(BookEntity), nameof(PublishDate), publishDate);

            PublishDate = publishDate;
        }
    }
}
