using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace dimaaaaaaaaaaaaaaaaaaaaa.Pages.user
{
    public class registrModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Имя и фамилия обязательны")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Имя должно содержать от 2 до 100 символов")]
        public string FullName { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Введите корректный email")]
        public string Email { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Пароль обязателен")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль должен содержать минимум 6 символов")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Подтвердите пароль")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Пароли не совпадают")]
        public string ConfirmPassword { get; set; }

        [BindProperty]
        [Phone(ErrorMessage = "Введите корректный номер телефона")]
        public string Phone { get; set; }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Проверка на существующего пользователя    
            if (IsEmailExists(Email))
            {
                ModelState.AddModelError("Email", "Пользователь с таким email уже существует");
                return Page();
            }

            // Здесь будет сохранение пользователя в БД    
            // Например: _context.Users.Add(new User { ... });    

            // После успешной регистрации перенаправляем на главную или в личный кабинет    
            return RedirectToPage("/home/index");
        }

        private bool IsEmailExists(string email)
        {
            // Здесь проверка в БД    
            // Например: return _context.Users.Any(u => u.Email == email);    
            return false; // Временное значение    
        }
    }
}

