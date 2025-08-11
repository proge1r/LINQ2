using System;
using PhoneApp.Models;
using PhoneApp.Services;

namespace PhoneApp
{
    public static class Runner5
    {
        public static void Run(Phone[] phones)
        {
            Console.WriteLine("\nСтатистика по производителям:");
            foreach (var (Manufacturer, Count) in PhoneStatisticsService.GetPhonesByManufacturer(phones))
            {
                Console.WriteLine($"{Manufacturer}: {Count}");
            }
            Console.WriteLine("\nСтатистика по моделям:");
            foreach (var (Model, Count) in PhoneStatisticsService.GetPhonesByModel(phones))
            {
                Console.WriteLine($"{Model}: {Count}");
            }

            Console.WriteLine("\nСтатистика по годам выпуска:");
            foreach (var (Year, Count) in PhoneStatisticsService.GetPhonesByYear(phones))
            {
                Console.WriteLine($"{Year}: {Count}");
            }



        }
    }
}
