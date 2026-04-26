using System.ComponentModel.DataAnnotations;

namespace BookAPI.Server.Contracts.Books;

public sealed record CreateBookRequest(
    [param: Required] string Title,
    [param: Required] string Author,
    [param: Required] DateOnly PublishDate
);