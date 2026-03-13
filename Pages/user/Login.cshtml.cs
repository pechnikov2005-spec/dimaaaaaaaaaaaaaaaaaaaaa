using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace dimaaaaaaaaaaaaaaaaaaaaa.Pages.user
{
    public class loginModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "email обязателен")]
        [EmailAddress(ErrorMessage = "введите корректный email")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "пароль обязателен")]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; }

        [BindProperty]
        [Display(Name = "Запомнить меня")]
        public bool RememberMe { get; set; }

        public string ErrorMessage { get; set; }

        public void OnGet()
        {
            ErrorMessage = string.Empty;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            if (Email == "admin@gmail.com" && Password == "123344")
            {
                return RedirectToPage("/Admin/admin");
    
            }
            else
            {
                return RedirectToPage("/home/home");
            }

            // Если пользователь не найден
            ErrorMessage = "неверный email или пароль";
            return Page();
        }
    }
}