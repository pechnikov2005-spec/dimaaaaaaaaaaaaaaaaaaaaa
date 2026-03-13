using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace dimaaaaaaaaaaaaaaaaaaaaa.Pages.Admin
{
    public class EditUserModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Имя и фамилия обязательны")]
        [Display(Name = "Имя и фамилия")]
        public string FullName { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Введите корректный email")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [BindProperty]
        [Display(Name = "Телефон")]
        public string Phone { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Роль обязательна")]
        [Display(Name = "Роль")]
        public string Role { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Статус обязателен")]
        [Display(Name = "Статус")]
        public string Status { get; set; }

        // ID пользователя для редактирования
        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public IActionResult OnGet(int id)
        {
            Id = id;

            // Здесь загрузка данных пользователя из базы по Id
            // Пример заполнения формы:
            if (id == 1)
            {
                FullName = "Иван Иванов";
                Email = "ivan@mail.com";
                Phone = "+7 (999) 123-45-67";
                Role = "student";
                Status = "active";
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Здесь сохранение данных пользователя в базу

            // Перенаправление обратно в админку
            return RedirectToPage("/Admin/Index");
        }
    }
}