using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DisasterAlleviation.Models;
using System.Threading.Tasks;

namespace DisasterAlleviation.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly UserManager<UserReg> _userManager;
        private readonly SignInManager<UserReg> _signInManager;

        public RegisterModel(UserManager<UserReg> userManager, SignInManager<UserReg> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public class InputModel
        {
            [BindProperty]
            public string FullName { get; set; } = string.Empty;

            [BindProperty]
            public string Email { get; set; } = string.Empty;

            [BindProperty]
            public string Password { get; set; } = string.Empty;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = new UserReg
            {
                FullName = Input.FullName,
                Email = Input.Email,
                UserName = Input.Email
            };

            // Create user in the database (Azure SQL via EF Core)
            var result = await _userManager.CreateAsync(user, Input.Password);

            if (result.Succeeded)
            {
                // Automatically log in the user after successful registration
                await _signInManager.SignInAsync(user, isPersistent: false);

                // Redirect to home page (or dashboard)
                return RedirectToPage("/Index");
            }

            // If registration failed, show the errors
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return Page();
        }
    }
}
