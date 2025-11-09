using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Service.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System;

namespace StudentNameRazorPages.Pages.Admin.Reports
{
    [Authorize(Roles = "Admin")]
    public class NewsArticleReportModel : PageModel
    {
        private readonly ISystemAccountService _accountService;

        public NewsArticleReportModel(ISystemAccountService accountService)
        {
            _accountService = accountService;
        }

        public IEnumerable<NewsArticleReportDto> ReportData { get; set; } = new List<NewsArticleReportDto>();

        [BindProperty(SupportsGet = true)]
        public DateTime StartDate { get; set; } = DateTime.Today.AddMonths(-1); // Default to last month

        [BindProperty(SupportsGet = true)]
        public DateTime EndDate { get; set; } = DateTime.Today; // Default to today

        public void OnGet()
        {
            ReportData = _accountService.GetNewsArticleReport(StartDate, EndDate);
        }

        public IActionResult OnPostGenerateReport()
        {
            // OnPost will automatically bind StartDate and EndDate
            ReportData = _accountService.GetNewsArticleReport(StartDate, EndDate);
            return Page();
        }
    }
}
