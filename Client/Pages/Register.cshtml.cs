using Client.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class RegisterModel : PageModel
{
    private readonly AuthService _auth;

    public RegisterModel(AuthService auth)
    {
        _auth = auth;
    }

    [BindProperty] public string Username { get; set; }
    [BindProperty] public string Password { get; set; }

    public async Task<IActionResult> OnPost()
    {
        await _auth.Register(Username, Password);
        return RedirectToPage("Login");
    }
}
