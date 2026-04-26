using System.ComponentModel.DataAnnotations;

namespace BookAPI.Application.Models;

public sealed record Book(
    Guid Id,
    [property: Required] string Title,
    [property: Required] string Author,
    [property: Required] DateOnly PublishDate);