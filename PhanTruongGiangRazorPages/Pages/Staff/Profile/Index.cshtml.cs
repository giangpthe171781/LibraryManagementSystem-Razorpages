using BusinessObjects.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Service.Interfaces;
using System.Security.Claims;

namespace StudentNameRazorPages.Pages.Staff.Profile
{
    [Authorize(Roles = "Staff")]
    public class IndexModel : PageModel
    {
        private readonly ISystemAccountService _accountService;

        public IndexModel(ISystemAccountService accountService)
        {
            _accountService = accountService;
        }

        [BindProperty]
        public SystemAccount Account { get; set; } = default!;

        [TempData]
        public string StatusMessage { get; set; } = "";

        public IActionResult OnGet()
        {
            var accountIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (accountIdClaim == null || !short.TryParse(accountIdClaim.Value, out short accountId))
            {
                return RedirectToPage("/Login"); // Or AccessDenied
            }

            Account = _accountService.GetAccountById(accountId);
            if (Account == null)
            {
                return NotFound();
            }
            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                StatusMessage = "Error: Invalid profile data.";
                return Page();
            }

            try
            {
                var existingAccount = _accountService.GetAccountById(Account.AccountID);
                if (existingAccount == null)
                {
                    return NotFound();
                }

                // Update only allowed fields for profile
                existingAccount.AccountName = Account.AccountName;
                existingAccount.AccountEmail = Account.AccountEmail;
                // Password update logic (optional, if you want to allow password change here)
                if (!string.IsNullOrEmpty(Account.AccountPassword))
                {
                    existingAccount.AccountPassword = Account.AccountPassword;
                }

                _accountService.UpdateAccount(existingAccount);
                StatusMessage = "Profile updated successfully.";
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error updating profile: {ex.Message}";
                return Page();
            }
        }
    }
}
