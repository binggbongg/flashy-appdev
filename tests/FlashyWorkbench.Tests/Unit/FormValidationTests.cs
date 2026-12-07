using System.ComponentModel.DataAnnotations;
using FlashyWorkbench.Core.DTOs.Decks;
using FlashyWorkbench.Core.DTOs.Flashcards;
using FlashyWorkbench.Core.DTOs.Tags;
using Xunit;

namespace FlashyWorkbench.Tests.Unit;

public sealed class FormValidationTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void DeckName_InvalidValue_IsRejected(
        string name)
    {
        var form = new DeckFormDto
        {
            Name = name
        };

        Assert.False(IsValid(form));
    }

    [Fact]
    public void DeckName_TooLong_IsRejected()
    {
        var form = new DeckFormDto
        {
            Name = new string('A', 151)
        };

        Assert.False(IsValid(form));
    }

    [Fact]
    public void Deck_ValidInput_IsAccepted()
    {
        var form = new DeckFormDto
        {
            Name = "Application Development",
            Description = "Study materials"
        };

        Assert.True(IsValid(form));
    }

    [Fact]
    public void TagName_TooLong_IsRejected()
    {
        var form = new TagFormDto
        {
            Name = new string('A', 101)
        };

        Assert.False(IsValid(form));
    }

    [Fact]
    public void Tag_ValidInput_IsAccepted()
    {
        var form = new TagFormDto
        {
            Name = "Programming"
        };

        Assert.True(IsValid(form));
    }

    [Fact]
    public void Flashcard_WithoutDeck_IsRejected()
    {
        var form = new FlashcardFormDto
        {
            Question = "What is CRUD?",
            Answer = "Create, Read, Update, Delete"
        };

        Assert.False(IsValid(form));
    }

    [Fact]
    public void Flashcard_WithoutAnswer_IsRejected()
    {
        var form = new FlashcardFormDto
        {
            DeckId = Guid.NewGuid(),
            Question = "What is CRUD?",
            Answer = ""
        };

        Assert.False(IsValid(form));
    }

    [Fact]
    public void Flashcard_ValidInput_IsAccepted()
    {
        var form = new FlashcardFormDto
        {
            DeckId = Guid.NewGuid(),

            Question = "What is CRUD?",

            Answer = "Create, Read, Update, Delete",

            Explanation = null
        };

        Assert.True(IsValid(form));
    }

    private static bool IsValid(object model)
    {
        var context = new ValidationContext(model);

        var results = new List<ValidationResult>();

        return Validator.TryValidateObject(
            model,
            context,
            results,
            validateAllProperties: true);
    }
}