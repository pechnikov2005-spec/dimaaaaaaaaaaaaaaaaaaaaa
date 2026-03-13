using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace dimaaaaaaaaaaaaaaaaaaaaa.Pages.user
{
    public class newezayavkaModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Выберите курс")]
        [Display(Name = "Курс")]
        public int CourseId { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Выберите форму обучения")]
        [Display(Name = "Форма обучения")]
        public string StudyFormat { get; set; }

        [BindProperty]
        [Display(Name = "Комментарий")]
        public string Comment { get; set; }

        public void OnGet()
        {
            StudyFormat = "online"; // значение по умолчанию
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Здесь сохранение заявки в базу данных
            // Получаем текущего пользователя через User.Identity.Name

            TempData["SuccessMessage"] = "Заявка успешно отправлена";
            return RedirectToPage("/user/zayavki");
        }
    }
}