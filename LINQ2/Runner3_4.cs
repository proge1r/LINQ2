using System;
using PhoneApp.Models;
using PhoneApp.Services;

namespace PhoneApp
{
    public static class Runner3_4
    {
        public static void Run(Phone[] phones)
        {
            Console.WriteLine("\n------ Phones -------");
            

            Console.WriteLine($"Всего телефонов: {PhoneService.CountPhones(phones)}");
            Console.WriteLine($"Телефонов с ценой больше 100: {PhoneService.CountPriceGreaterThan(phones, 100)}");
            Console.WriteLine($"Телефонов с ценой от 400 до 700: {PhoneService.CountPriceInRange(phones, 400, 700)}");

            string manufacturer = "Samsung";
            Console.WriteLine($"Телефонов производителя {manufacturer}: {PhoneService.CountByManufacturer(phones, manufacturer)}");

            Console.WriteLine($"Телефон с минимальной ценой: {PhoneService.GetMinPricePhone(phones)}");
            Console.WriteLine($"Телефон с максимальной ценой: {PhoneService.GetMaxPricePhone(phones)}");

            Console.WriteLine($"Самый старый телефон: {PhoneService.GetOldestPhone(phones)}");
            Console.WriteLine($"Самый свежий телефон: {PhoneService.GetNewestPhone(phones)}");

            Console.WriteLine($"Средняя цена телефонов: {PhoneService.GetAveragePrice(phones):C}");


            //4
            Console.WriteLine("\n"+@"Пять самых дорогих телефонов:");
            foreach (var phone in PhoneAdvancedService.GetTopExpensivePhones(phones))
                Console.WriteLine(phone);

            Console.WriteLine("\nПять самых дешевых телефонов:");
            foreach (var phone in PhoneAdvancedService.GetTopCheapPhones(phones))
                Console.WriteLine(phone);

            Console.WriteLine("\nТри самых старых телефона:");
            foreach (var phone in PhoneAdvancedService.GetOldestPhones(phones))
                Console.WriteLine(phone);

            Console.WriteLine("\nТри самых новых телефона:");
            foreach (var phone in PhoneAdvancedService.GetNewestPhones(phones))
                Console.WriteLine(phone);

        }
    }
}
