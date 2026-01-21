using Microsoft.EntityFrameworkCore;
using Salon.Core.Entities;
using Salon.Core;
using Salon.Core.Enums;

namespace Salon.Infrastructure.Data
{
    public static class SeedData
    {
        public static UserRole Admin { get; private set; }

        public static async Task InitializeAsync(ApplicationDbContext context)
        {
            // Проверяем, есть ли уже данные
            if (await context.Users.AnyAsync())
                return;

            // Создаем администратора
            var adminUser = new User
            {
                FirstName = "Admin",
                LastName = "Admin",
                Email = "admin@siyai.ru",
                PasswordHash = "hashed_password_here", // В реальном приложении используйте хеширование
                Phone = "+79991234567",
                Role = Admin ,
                CreatedAt = DateTime.UtcNow
            };

            context.Users.Add(adminUser);
            await context.SaveChangesAsync();

            // Создаем настройки салона
            var salonSettings = new SalonSettings
            {
                Name = "Салон красоты «Сияй»",
                Address = "ул. Примерная, д. 10, Москва",
                Phone = "+7 (495) 123-45-67",
                Email = "info@siyai.ru",
                OpeningTime = new TimeSpan(9, 0, 0),
                ClosingTime = new TimeSpan(21, 0, 0),
                BookingIntervalMinutes = 30,
                MaxAdvanceBookingDays = 30,
                UpdatedAt = DateTime.UtcNow
            };

            context.SalonSettings.Add(salonSettings);
            await context.SaveChangesAsync();

            Console.WriteLine("Seed data created successfully.");
        }
    }
}