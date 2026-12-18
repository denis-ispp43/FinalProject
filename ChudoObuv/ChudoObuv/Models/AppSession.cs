using System;
using System.Collections.Generic;
using System.Text;

namespace ChudoObuv.Models
{
    public static class AppSession
    {
        public static User? CurrentUser { get; set; }

        public static bool IsAuthorized => CurrentUser != null;

        public static List<User> TestUsers { get; } = new()
        {
            new User { UserId = 1, LastName = "Иванов", FirstName = "Иван", MiddleName = "Сергеевич", Login = "isivanov", RoleName = "Администратор" },
            new User { UserId = 2, LastName = "Петров", FirstName = "Пётр", MiddleName = "Алексеевич", Login = "papetrov", RoleName = "Менеджер" },
            new User { UserId = 3, LastName = "Сидорова", FirstName = "Анна", MiddleName = "Дмитриевна", Login = "asidorova", RoleName = "Авторизованный пользователь" }
        };
        public static List<OrderItem> CurrentCart { get; } = new();
        public static List<Order> Orders { get; } = new();

    }
}
