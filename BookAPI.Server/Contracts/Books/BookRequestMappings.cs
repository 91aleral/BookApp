using BookAPI.Application.Models;

namespace BookAPI.Server.Contracts.Books;

public static class BookRequestMappings
{
    public static Book ToCreateModel(this CreateBookRequest request) =>
        new(
            Id: Guid.Empty,
            Title: request.Title,
            Author: request.Author,
            PublishDate: request.PublishDate
        );

    public static Book ToUpdateModel(this UpdateBookRequest request, Guid id) =>
        new(
            Id: id,
            Title: request.Title,
            Author: request.Author,
            PublishDate: request.PublishDate
        );
}