using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using Service;
using BusinessObjects.Models;
using PhanTruongGiangRazorPages.Hubs; // Updated using statement
using PhanTruongGiangRazorPages.Extensions; // Updated using statement

namespace PhanTruongGiangRazorPages.Pages.Admin // Updated Namespace
{
    public class AccountsModel : PageModel
    {
        private readonly IAccountService _accountService;
        private readonly IHubContext<NewsHub> _hubContext;

        public AccountsModel(IAccountService accountService, IHubContext<NewsHub> hubContext)
        {
            _accountService = accountService;
            _hubContext = hubContext;
        }

        public IEnumerable<SystemAccount> Accounts { get; set; } = new List<SystemAccount>();
        public string SearchTerm { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string MessageType { get; set; } = string.Empty;

        [BindProperty]
        public SystemAccount Account { get; set; } = new SystemAccount();

        public async Task<IActionResult> OnGetAsync(string searchTerm = "")
        {
            // Check admin authorization directly
            if (!HttpContext.Session.IsAdmin())
            {
                return RedirectToPage("/Login");
            }

            SearchTerm = searchTerm;

            if (string.IsNullOrEmpty(searchTerm))
            {
                Accounts = await _accountService.GetAllAccountsAsync();
            }
            else
            {
                Accounts = await _accountService.SearchAccountsAsync(searchTerm);
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            if (!HttpContext.Session.IsAdmin())
            {
                return RedirectToPage("/Login");
            }

            if (!ModelState.IsValid)
            {
                await LoadAccountsAsync();
                return Page();
            }

            var success = await _accountService.AddAccountAsync(Account);
            if (success)
            {
                Message = "Account added successfully!";
                MessageType = "success";

                // Send SignalR notification
                await _hubContext.Clients.All.SendAsync("AccountCreated", Account.AccountName);
            }
            else
            {
                Message = "Failed to add account. Email might already exist.";
                MessageType = "danger";
            }

            await LoadAccountsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!HttpContext.Session.IsAdmin())
            {
                return RedirectToPage("/Login");
            }

            if (!ModelState.IsValid)
            {
                await LoadAccountsAsync();
                return Page();
            }

            var success = await _accountService.UpdateAccountAsync(Account);
            if (success)
            {
                Message = "Account updated successfully!";
                MessageType = "success";

                // Send SignalR notification
                await _hubContext.Clients.All.SendAsync("AccountUpdated", Account.AccountName);
            }
            else
            {
                Message = "Failed to update account.";
                MessageType = "danger";
            }

            await LoadAccountsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(short id)
        {
            if (!HttpContext.Session.IsAdmin())
            {
                return RedirectToPage("/Login");
            }

            var account = await _accountService.GetAccountByIdAsync(id);
            var success = await _accountService.DeleteAccountAsync(id);

            if (success)
            {
                Message = "Account deleted successfully!";
                MessageType = "success";

                // Send SignalR notification
                if (account != null)
                {
                    await _hubContext.Clients.All.SendAsync("AccountDeleted", account.AccountName);
                }
            }
            else
            {
                Message = "Failed to delete account.";
                MessageType = "danger";
            }

            await LoadAccountsAsync();
            return Page();
        }

        public async Task<IActionResult> OnGetAccountAsync(short id)
        {
            if (!HttpContext.Session.IsAdmin())
            {
                return RedirectToPage("/Login");
            }

            var account = await _accountService.GetAccountByIdAsync(id);
            if (account != null)
            {
                return new JsonResult(account);
            }
            return new JsonResult(null);
        }

        private async Task LoadAccountsAsync()
        {
            Accounts = await _accountService.GetAllAccountsAsync();
        }
    }
}
