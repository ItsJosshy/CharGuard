using CharGuard.Models;
using CharGuard.Services;

namespace CharGuard.Tests;

public class CharacterValidationServiceTests
{
    private readonly CharacterValidationService _service = new();

    [Fact]
    public void Validate_WhenAllCharactersAreValid_ReturnsNoInvalidCharacters()
    {
        CharacterValidationResult result = Validate("abc123", "a1b2c3");

        Assert.True(result.IsValid);
        Assert.Empty(result.InvalidOccurrences);
        Assert.Empty(result.UniqueInvalidCharacters);
    }

    [Fact]
    public void Validate_WhenOneInvalidCharacterExists_ReturnsIt()
    {
        CharacterValidationResult result = Validate("abc", "abd");

        Assert.False(result.IsValid);
        Assert.Equal(['d'], result.InvalidOccurrences);
        Assert.Equal(['d'], result.UniqueInvalidCharacters);
    }

    [Fact]
    public void Validate_WhenMultipleInvalidCharactersExist_ReturnsThemInOrder()
    {
        CharacterValidationResult result = Validate("abc", "axb#c");

        Assert.Equal(['x', '#'], result.InvalidOccurrences);
        Assert.Equal(['x', '#'], result.UniqueInvalidCharacters);
    }

    [Fact]
    public void Validate_WhenInvalidCharactersRepeat_PreservesOccurrencesAndUniqueFirstSeenOrder()
    {
        CharacterValidationResult result = Validate("ab", "cacada");

        Assert.Equal(['c', 'c', 'd'], result.InvalidOccurrences);
        Assert.Equal(['c', 'd'], result.UniqueInvalidCharacters);
    }

    [Fact]
    public void Validate_WhenAllowedCharactersAreEmpty_TreatsEveryInputCharacterAsInvalid()
    {
        CharacterValidationResult result = Validate(string.Empty, "abc");

        Assert.Equal(['a', 'b', 'c'], result.InvalidOccurrences);
        Assert.Equal(['a', 'b', 'c'], result.UniqueInvalidCharacters);
    }

    [Fact]
    public void Validate_WhenInputStringIsEmpty_ReturnsNoInvalidCharacters()
    {
        CharacterValidationResult result = Validate("abc", string.Empty);

        Assert.True(result.IsValid);
        Assert.Empty(result.InvalidOccurrences);
        Assert.Empty(result.UniqueInvalidCharacters);
    }

    [Fact]
    public void Validate_WhenNonAsciiCharacterIsNotAllowed_ReturnsIt()
    {
        CharacterValidationResult result = Validate("abc123", "a£1");

        Assert.Equal(['£'], result.InvalidOccurrences);
        Assert.Equal(['£'], result.UniqueInvalidCharacters);
    }

    [Fact]
    public void Validate_HandlesQuotesAndPunctuationLiterally()
    {
        CharacterValidationResult result = Validate("abcd\"'.,", "a\"b.c'd,;");

        Assert.Equal([';'], result.InvalidOccurrences);
        Assert.Equal([';'], result.UniqueInvalidCharacters);
    }

    [Fact]
    public void Validate_HandlesWhitespaceLiterally()
    {
        CharacterValidationResult result = Validate("ab ", "a b\t");

        Assert.Equal(['\t'], result.InvalidOccurrences);
        Assert.Equal(['\t'], result.UniqueInvalidCharacters);
    }

    private CharacterValidationResult Validate(string allowedCharacters, string inputToValidate)
    {
        return _service.Validate(allowedCharacters, inputToValidate);
    }
}
