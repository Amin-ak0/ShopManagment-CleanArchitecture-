using Client.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class LoginModel : PageModel
{
    private readonly AuthService _auth;

    public LoginModel(AuthService auth)
    {
        _auth = auth;
    }

    [BindProperty] public string Username { get; set; }
    [BindProperty] public string Password { get; set; }

    public string? Error { get; set; }

    public async Task<IActionResult> OnPost()
    {
        var token = await _auth.Login(Username, Password);
        if (token == null)
        {
            Error = "Invalid login";
            return Page();
        }

        return RedirectToPage("Index");
    }
}
