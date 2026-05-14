using CharGuard.Models;

namespace CharGuard.Services;

public interface ICharacterValidationService
{
    CharacterValidationResult Validate(string allowedCharacters, string inputToValidate);
}
