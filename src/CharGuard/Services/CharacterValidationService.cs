using CharGuard.Models;

namespace CharGuard.Services;

public sealed class CharacterValidationService : ICharacterValidationService
{
    public CharacterValidationResult Validate(string allowedCharacters, string inputToValidate)
    {
        ArgumentNullException.ThrowIfNull(allowedCharacters);
        ArgumentNullException.ThrowIfNull(inputToValidate);

        HashSet<char> allowedCharacterSet = allowedCharacters.ToHashSet();
        HashSet<char> seenInvalidCharacters = [];
        List<char> invalidOccurrences = [];
        List<char> uniqueInvalidCharacters = [];

        foreach (char character in inputToValidate)
        {
            if (allowedCharacterSet.Contains(character))
            {
                continue;
            }

            invalidOccurrences.Add(character);

            if (seenInvalidCharacters.Add(character))
            {
                uniqueInvalidCharacters.Add(character);
            }
        }

        return new CharacterValidationResult(
            invalidOccurrences.AsReadOnly(),
            uniqueInvalidCharacters.AsReadOnly());
    }
}
