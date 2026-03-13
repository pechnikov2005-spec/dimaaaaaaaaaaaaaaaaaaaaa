using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace dimaaaaaaaaaaaaaaaaaaaaa.Pages.user
{
    public class zayavkiModel : PageModel
    {
        public List<Zayavka> Zayavki { get; set; }

        public void OnGet()
        {
            // Здесь загрузка из базы данных
            Zayavki = new List<Zayavka>
            {
                new Zayavka
                {
                    Id = 1,
                    Number = "Z-2025-001",
                    CourseName = "ASP.NET Core разработка",
                    StatusText = "активна",
                    StatusClass = "status-active",
                    DateCreated = "15.03.2025",
                    Duration = 72,
                    Price = 15000
                },
                new Zayavka
                {
                    Id = 2,
                    Number = "Z-2025-002",
                    CourseName = "UI/UX дизайн интерфейсов",
                    StatusText = "в обработке",
                    StatusClass = "status-pending",
                    DateCreated = "10.03.2025",
                    Duration = 120,
                    Price = 25000
                },
                new Zayavka
                {
                    Id = 3,
                    Number = "Z-2025-003",
                    CourseName = "Управление проектами (PM)",
                    StatusText = "завершена",
                    StatusClass = "status-completed",
                    DateCreated = "01.02.2025",
                    Duration = 40,
                    Price = 12000
                }
            };
        }
    }

    public class Zayavka
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string CourseName { get; set; }
        public string StatusText { get; set; }
        public string StatusClass { get; set; }
        public string DateCreated { get; set; }
        public int Duration { get; set; }
        public decimal Price { get; set; }
    }
}