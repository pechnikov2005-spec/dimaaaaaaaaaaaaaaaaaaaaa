using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace dimaaaaaaaaaaaaaaaaaaaaa.Pages.user
{
    public class logoutModel : PageModel
    {
        public async Task<IActionResult> OnGet()
        {
            // Выход из системы
            return RedirectToPage("/User/login");
        }
    }
}