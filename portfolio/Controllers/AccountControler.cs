
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace portfolio.Controllers;

public class AccountController : Controller
{
    private readonly IConfiguration _configuration;

    public AccountController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string username, string password)
    {
        var ownerUsername =
            _configuration["OwnerLogin:Username"];

        var ownerPassword =
            _configuration["OwnerLogin:Password"];

        if (string.IsNullOrWhiteSpace(ownerUsername) ||
            string.IsNullOrEmpty(ownerPassword))
        {
            throw new InvalidOperationException(
                "Owner login credentials are not configured.");
        }

        var usernameIsValid =
            string.Equals(username, ownerUsername, StringComparison.Ordinal);

        var passwordBytes = Encoding.UTF8.GetBytes(password ?? "");
        var expectedPasswordBytes = Encoding.UTF8.GetBytes(ownerPassword);

        var passwordIsValid =
            passwordBytes.Length == expectedPasswordBytes.Length &&
            CryptographicOperations.FixedTimeEquals(
                passwordBytes,
                expectedPasswordBytes);

        if (!usernameIsValid || !passwordIsValid)
        {
            ViewBag.Error = "Invalid username or password.";
            return View();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, ownerUsername),
            new Claim(ClaimTypes.Role, "Owner")
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
