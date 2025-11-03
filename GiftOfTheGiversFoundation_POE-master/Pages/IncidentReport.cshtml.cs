using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using DisasterAlleviation.Models;
using DisasterAlleviation.Data;
using System;
using System.Threading.Tasks;

namespace DisasterAlleviation.Pages
{
    public class IncidentReportModel : PageModel
    {
        private readonly ILogger<IncidentReportModel> _logger;
        private readonly ApplicationDbContext _context;

        public IncidentReportModel(ILogger<IncidentReportModel> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // Bind the form input to this property
        [BindProperty]
        public IncidentReport IncidentReport { get; set; } = new IncidentReport(); // Initialize to avoid null

        // GET request
        public void OnGet()
        {
        }

        // POST request: submit the incident report
        public async Task<IActionResult> OnPostAsync()
        {
            // Validate model
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please correct the errors in the form.";
                return Page();
            }

            try
            {
                // Automatically set creation date
                IncidentReport.CreatedAt = DateTime.Now;

                // Add to database (Azure SQL via EF Core)
                _context.IncidentReports.Add(IncidentReport);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Incident report submitted successfully!";
                return RedirectToPage(); // reload page
            }
            catch (Exception ex)
            {
                // Log detailed error for debugging
                _logger.LogError(ex, "Error occurred while saving the incident report.");

                TempData["ErrorMessage"] = "Failed to submit the incident report. Please try again.";
                return Page();
            }
        }
    }
}
