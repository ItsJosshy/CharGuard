using System.ComponentModel.DataAnnotations;
using CharGuard.Models;
using CharGuard.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CharGuard.Pages;

public class IndexModel : PageModel
{
    public const string AllowedCharactersExample = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-_.~!#$&'()*+,/:;=?@[]";
    public const string InputToValidateExample = "w%qn*^@Z3%\"<s£BH4G4#T!<wO:9\"@7";

    private readonly ICharacterValidationService _characterValidationService;

    public IndexModel(ICharacterValidationService characterValidationService)
    {
        _characterValidationService = characterValidationService;
    }

    [BindProperty]
    [Display(Name = "Allowed Characters")]
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string AllowedCharacters { get; set; } = string.Empty;

    [BindProperty]
    [Display(Name = "String to Validate")]
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string InputToValidate { get; set; } = string.Empty;

    public CharacterValidationResult? Result { get; private set; }

    public bool HasSubmitted { get; private set; }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        HasSubmitted = true;
        bool inputWasMissing = InputToValidate is null;

        AllowedCharacters ??= string.Empty;
        InputToValidate ??= string.Empty;

        if (AllowedCharacters.Length == 0)
        {
            ModelState.AddModelError(nameof(AllowedCharacters), "Enter at least one allowed character.");
        }

        if (inputWasMissing)
        {
            ModelState.AddModelError(nameof(InputToValidate), "Enter a string to validate.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        Result = _characterValidationService.Validate(AllowedCharacters, InputToValidate);
        return Page();
    }
}
