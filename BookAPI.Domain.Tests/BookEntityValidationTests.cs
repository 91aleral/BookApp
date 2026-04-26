using BookAPI.Domain.Entities;
using BookAPI.Domain.Exceptions;
using FluentAssertions;

namespace BookAPI.Domain.Tests;

[TestClass]
public class BookEntityValidationTests
{
    private static readonly DateOnly ValidPublishDate = new(2020, 1, 1);
    private static readonly DateOnly ValidMaxAllowedPublishDate = new(2030, 1, 1);

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void Constructor_ShouldThrowRequiredValueException_WhenTitleIsMissing(string? invalidTitle)
    {
        var act = () => new BookEntity(invalidTitle!, "Valid Author", ValidPublishDate, ValidMaxAllowedPublishDate);

        var ex = Assert.Throws<DomainValidationException.RequiredValueException>(act);
        ex.Message.Should().Contain("BookEntity.Title");
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void Constructor_ShouldThrowRequiredValueException_WhenAuthorIsMissing(string? invalidAuthor)
    {
        var act = () => new BookEntity("Valid Title", invalidAuthor!, ValidPublishDate, ValidMaxAllowedPublishDate);

        var ex = Assert.Throws<DomainValidationException.RequiredValueException>(act);
        ex.Message.Should().Contain("BookEntity.Author");
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void UpdateDetails_ShouldThrowRequiredValueException_WhenTitleIsMissing(string? invalidTitle)
    {
        var entity = CreateValidEntity();

        var act = () => entity.UpdateDetails(invalidTitle!, "Valid Author", ValidPublishDate, ValidMaxAllowedPublishDate);

        var ex = Assert.Throws<DomainValidationException.RequiredValueException>(act);
        ex.Message.Should().Contain("BookEntity.Title");
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void UpdateDetails_ShouldThrowRequiredValueException_WhenAuthorIsMissing(string? invalidAuthor)
    {
        var entity = CreateValidEntity();

        var act = () => entity.UpdateDetails("Valid Title", invalidAuthor!, ValidPublishDate, ValidMaxAllowedPublishDate);

        var ex = Assert.Throws<DomainValidationException.RequiredValueException>(act);
        ex.Message.Should().Contain("BookEntity.Author");
    }

    [TestMethod]
    public void Constructor_ShouldThrowInvalidDateException_WhenPublishDateIsOutOfRange()
    {
        var invalidPublishDate = ValidMaxAllowedPublishDate.AddDays(1);

        var act = () => new BookEntity("Valid Title", "Valid Author", invalidPublishDate, ValidMaxAllowedPublishDate);

        var ex = Assert.Throws<DomainValidationException.InvalidDateException>(act);
        ex.Message.Should().Contain("BookEntity.PublishDate");
    }

    [TestMethod]
    public void UpdateDetails_ShouldThrowInvalidDateException_WhenPublishDateIsOutOfRange()
    {
        var entity = CreateValidEntity();
        var invalidPublishDate = ValidMaxAllowedPublishDate.AddDays(1);

        var act = () => entity.UpdateDetails("Valid Title", "Valid Author", invalidPublishDate, ValidMaxAllowedPublishDate);

        var ex = Assert.Throws<DomainValidationException.InvalidDateException>(act);
        ex.Message.Should().Contain("BookEntity.PublishDate");
    }

    private static BookEntity CreateValidEntity()
        => new("Valid Title", "Valid Author", ValidPublishDate, ValidMaxAllowedPublishDate);
}
