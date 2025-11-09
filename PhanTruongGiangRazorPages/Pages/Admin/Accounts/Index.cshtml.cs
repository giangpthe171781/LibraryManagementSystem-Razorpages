using BusinessObjects.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using Service.Interfaces;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.SignalR;
using StudentNameRazorPages.Hubs;

namespace StudentNameRazorPages.Pages.Admin.Accounts
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly ISystemAccountService _accountService;
        private readonly IConfiguration _configuration;
        private readonly IHubContext<AccountHub> _hubContext;


        public IndexModel(
    ISystemAccountService accountService,
    IConfiguration configuration,
    IHubContext<AccountHub> hubContext) // ✅
        {
            _accountService = accountService;
            _configuration = configuration;
            _hubContext = hubContext;
        }


        public IList<SystemAccount> SystemAccount { get; set; } = new List<SystemAccount>();

        [BindProperty]
        public SystemAccount CreateAccount { get; set; } = new();

        [BindProperty]
        public SystemAccount EditAccount { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        [ValidateNever]
        public string? SearchTerm { get; set; }

        [TempData]
        public string StatusMessage { get; set; } = "";

        public void OnGet()
        {
            LoadRoleValues();
            SystemAccount = _accountService.SearchAccounts(SearchTerm).ToList();
        }

        public IActionResult OnPostSearch()
        {
            return RedirectToPage(new { SearchTerm });
        }

        public async Task<IActionResult> OnPostDeleteAsync(short id)
        {
            try
            {
                _accountService.DeleteAccount(id);
                await _hubContext.Clients.All.SendAsync("ReceiveAccountDeleted", id);
                StatusMessage = "Deleted.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            LoadRoleValues();

            if (!ModelState.IsValid)
            {
                var errors = string.Join(" | ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                StatusMessage = "Invalid data (Create): " + errors;
                return Page();
            }

            try
            {
                _accountService.AddAccount(CreateAccount);
                await _hubContext.Clients.All.SendAsync("ReceiveAccountCreated", CreateAccount);
                StatusMessage = "Created.";
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}\n{ex.StackTrace}";
                return Page();
            }
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            LoadRoleValues();

            if (!ModelState.IsValid)
            {
                StatusMessage = "Invalid data (Edit).";
                return Page();
            }

            try
            {
                var acc = _accountService.GetAccountById(EditAccount.AccountID);
                if (acc == null)
                {
                    StatusMessage = "Not found.";
                    return Page();
                }

                acc.AccountName = EditAccount.AccountName;
                acc.AccountEmail = EditAccount.AccountEmail;
                acc.AccountRole = EditAccount.AccountRole;

                if (!string.IsNullOrEmpty(EditAccount.AccountPassword))
                {
                    acc.AccountPassword = EditAccount.AccountPassword;
                }

                _accountService.UpdateAccount(acc);
                await _hubContext.Clients.All.SendAsync("ReceiveAccountUpdated", acc);
                StatusMessage = "Updated.";
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
                return Page();
            }
        }

        private void LoadRoleValues()
        {
            ViewData["AdminRole"] = _configuration.GetValue<int>("Roles:Admin");
            ViewData["StaffRole"] = _configuration.GetValue<int>("Roles:Staff");
            ViewData["LecturerRole"] = _configuration.GetValue<int>("Roles:Lecturer");
        }
    }
}