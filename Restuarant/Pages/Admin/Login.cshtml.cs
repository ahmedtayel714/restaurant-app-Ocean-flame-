using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Restuarant.Pages.Admin
{
    public class LoginModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public LoginModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public void OnGet()
        {
            // Check if already logged in
            if (HttpContext.Session.GetString("AdminLoggedIn") == "true")
            {
                Response.Redirect("/Admin/Index");
            }
        }

        public IActionResult OnPost()
        {
            // Admin credentials come from configuration (user secrets or environment variables),
            // never from source code. See README.md, "Admin account".
            var validEmail = _configuration["AdminCredentials:Email"];
            var validPassword = _configuration["AdminCredentials:Password"];

            if (string.IsNullOrWhiteSpace(validEmail) || string.IsNullOrWhiteSpace(validPassword))
            {
                TempData["Error"] = "Admin login is not configured. Set AdminCredentials:Email and AdminCredentials:Password.";
                return Page();
            }

            if (string.Equals(Email?.Trim(), validEmail, StringComparison.OrdinalIgnoreCase) && Password == validPassword)
            {
                // Set session
                HttpContext.Session.SetString("AdminLoggedIn", "true");
                HttpContext.Session.SetString("AdminEmail", Email);
                
                return RedirectToPage("/Admin/Index");
            }
            else
            {
                TempData["Error"] = "❌ Invalid email or password!";
                return Page();
            }
        }

        public IActionResult OnGetLogout()
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Admin/Login");
        }
    }
}
