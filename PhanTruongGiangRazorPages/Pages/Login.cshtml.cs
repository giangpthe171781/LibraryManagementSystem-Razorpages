using BusinessObjects.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Service.Interfaces;
using System.Security.Claims;

namespace StudentNameRazorPages.Pages
{
    public class LoginModel : PageModel
    {
        private readonly ISystemAccountService _accountService;
        private readonly IConfiguration _configuration;

        public LoginModel(ISystemAccountService accountService, IConfiguration configuration)
        {
            _accountService = accountService;
            _configuration = configuration;
        }

        [BindProperty]
        public string Email { get; set; } = null!;

        [BindProperty]
        public string Password { get; set; } = null!;

        [TempData]
        public string ErrorMessage { get; set; } = "";

        public void OnGet()
        {
            // Clear any existing error messages on page load
            ErrorMessage = "";
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ErrorMessage = "Please enter both email and password.";
                return Page();
            }

            // Check for default admin account from appsettings.json
            var adminEmail = _configuration["AdminAccount:Email"];
            var adminPassword = _configuration["AdminAccount:Password"];
            var adminRoleValue = _configuration.GetValue<int>("Roles:Admin");

            SystemAccount? account = null;

            if (Email == adminEmail && Password == adminPassword)
            {
                account = new SystemAccount
                {
                    AccountID = 0, // Placeholder ID for default admin
                    AccountName = "Admin",
                    AccountEmail = adminEmail,
                    AccountRole = adminRoleValue,
                    AccountPassword = adminPassword
                };
            }
            else
            {
                // Check against database accounts
                account = _accountService.GetAccountByEmailAndPassword(Email, Password);
            }

            if (account == null)
            {
                ErrorMessage = "Invalid email or password.";
                return Page();
            }

            // Get role name from configuration
            string roleName = "Unknown";
            if (account.AccountRole == _configuration.GetValue<int>("Roles:Admin"))
            {
                roleName = "Admin";
            }
            else if (account.AccountRole == _configuration.GetValue<int>("Roles:Staff"))
            {
                roleName = "Staff";
            }
            else if (account.AccountRole == _configuration.GetValue<int>("Roles:Lecturer"))
            {
                roleName = "Lecturer";
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, account.AccountID.ToString()),
                new Claim(ClaimTypes.Name, account.AccountName ?? account.AccountEmail!),
                new Claim(ClaimTypes.Email, account.AccountEmail!),
                new Claim(ClaimTypes.Role, roleName)
            };

            var claimsIdentity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true, // Keep user logged in across browser sessions
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8) // Cookie expiration
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // Redirect based on role or to a default page
            if (roleName == "Admin")
            {
                return RedirectToPage("/Admin/Accounts/Index"); // Redirect Admin to Account Management
            }
            else if (roleName == "Staff")
            {
                return RedirectToPage("/Staff/NewsArticles/Index"); // Redirect Staff to News Article Management
            }
            else if (roleName == "Lecturer")
            {
                return RedirectToPage("/Index"); // Redirect Lecturer to public news view
            }
            else
            {
                return RedirectToPage("/Index"); // Default redirect
            }
        }
    }
}
