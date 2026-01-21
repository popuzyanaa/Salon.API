using Salon.Core.Entities;
using System.Threading.Tasks;
using System;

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

            // Добавляем настройки салона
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