namespace CharGuard.Models;

public sealed record CharacterValidationResult(
    IReadOnlyList<char> InvalidOccurrences,
    IReadOnlyList<char> UniqueInvalidCharacters)
{
    public bool IsValid => InvalidOccurrences.Count == 0;

    public int InvalidOccurrenceCount => InvalidOccurrences.Count;

    public int UniqueInvalidCharacterCount => UniqueInvalidCharacters.Count;

    public string InvalidOccurrencesText => new(InvalidOccurrences.ToArray());

    public string UniqueInvalidCharactersText => new(UniqueInvalidCharacters.ToArray());
}
