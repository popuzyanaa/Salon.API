using Salon.Core.Entities;
using Salon.Core.Enums;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Salon.Infrastructure.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(ApplicationDbContext context)
        {
            // Проверяем, есть ли уже данные
            if (context.Users.Any() || context.Services.Any() || context.Masters.Any())
            {
                return; // База уже была заполнена
            }

            //// Добавляем пользователей
            //if (!context.Users.Any())
            //{
            //    // Добавляем администратора
            //    _ = context.Users.Add(new User
            //    {
            //        Email = "admin@siyai.ru",
            //        PasswordHash = "AQAAAAIAAYagAAAAEPjHX9kOqI/kC8Pcwun/0Gcn18Hc0aU5a7CMWgIJ78QqR4U5EmjZbSdKXXb0FRSMYw==", // Password123!
            //        Name = "Администратор",
            //        Phone = "+7 (900) 555-00-11",
            //        Role = UserRole.Admin, // Используем перечисление вместо строки
            //        IsActive = true,
            //        CreatedAt = DateTime.UtcNow
            //    });

            //    // Добавляем мастера
            //    context.Users.Add(new User
            //    {
            //        Email = "anna@siyai.ru",
            //        PasswordHash = "AQAAAAIAAYagAAAAEPjHX9kOqI/kC8Pcwun/0Gcn18Hc0aU5a7CMWgIJ78QqR4U5EmjZbSdKXXb0FRSMYw==",
            //        Name = "Анна Иванова",
            //        Phone = "+7 (900) 555-00-22",
            //        Role = UserRole.Master,
            //        IsActive = true,
            //        CreatedAt = DateTime.UtcNow
            //    });

            //    // Добавляем клиента
            //    context.Users.Add(new User
            //    {
            //        Email = "client@example.com",
            //        PasswordHash = "AQAAAAIAAYagAAAAEPjHX9kOqI/kC8Pcwun/0Gcn18Hc0aU5a7CMWgIJ78QqR4U5EmjZbSdKXXb0FRSMYw==",
            //        Name = "Мария Петрова",
            //        Phone = "+7 (900) 555-00-33",
            //        Role = UserRole.Client,
            //        IsActive = true,
            //        CreatedAt = DateTime.UtcNow
            //    });
            //}

            // Добавляем настройки салона (если класс SalonSettings существует)
            // Если класса нет, раскомментируйте код ниже только после создания класса
            
            if (!context.SalonSettings.Any())
            {
                context.SalonSettings.Add(new SalonSettings
                {
                    SalonName = "Салон красоты «Сияй»",
                    Phone = "+7 (900) 555-33-22",
                    Email = "info@siyai.ru",
                    Address = "ул. Цветочная, 12",
                    InstagramUrl = "https://instagram.com/siyai_salon",
                    WhatsAppUrl = "https://wa.me/79237850063",
                    TelegramUrl = "https://t.me/siyai_salon",
                    WorkDayStart = new TimeSpan(9, 0, 0),
                    WorkDayEnd = new TimeSpan(21, 0, 0),
                    WeekendStart = new TimeSpan(10, 0, 0),
                    WeekendEnd = new TimeSpan(18, 0, 0),
                    EmailNotifications = true,
                    SmsNotifications = true,
                    RemindersEnabled = true,
                    ReminderTimeHours = 24,
                    BookingIntervalMinutes = 30,
                    MaxBookingsPerSlot = 1
                });
            }
            

            await context.SaveChangesAsync();
        }
    }
}