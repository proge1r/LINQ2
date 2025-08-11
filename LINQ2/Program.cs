using System;
using System.Globalization;
using System.Threading;
using PhoneApp.Models;
using PhoneApp.Services;
using PhoneApp;

namespace LINQ2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("en-US");

            //1
            int[] numbers1 = { 777, 8, 999, 4, 5, 5, 6 };
            int[] numbers2 = { 4, 5, 6, 7, 8, 8 };
            NumberOperations.ShowOperations(numbers1, numbers2);

            //2
            Device[] devices1 = new Device[]
            {
            new Device("iPhone 13", "Apple", 999),
            new Device("Galaxy S21", "Samsung", 799),
            new Device("ThinkPad X1", "Lenovo", 1200),
            new Device("MacBook Pro", "Apple", 2000),
            new Device("Pixel 7", "Google", 850),
            };

            Device[] devices2 = new Device[]
            {
            new Device("Galaxy Note 20", "Samsung", 999),
            new Device("Surface Pro", "Microsoft", 1100),
            new Device("MacBook Air", "Apple", 1500),
            new Device("Yoga", "Lenovo", 1000),
            };
            DeviceOperations.ShowOperations(devices1, devices2);

            //--
            Phone[] phones = new Phone[]
            {
                new Phone { Name = "iPhone 1", Manufacturer = "Apple", Price = 299, ReleaseDate = new DateTime(1999, 9, 24) },
                new Phone { Name = "Galaxy S21", Manufacturer = "Samsung", Price = 699, ReleaseDate = new DateTime(2004, 1, 29) },
                new Phone { Name = "Pixel 6", Manufacturer = "Google", Price = 599, ReleaseDate = new DateTime(2009, 10, 28) },
                new Phone { Name = "Nokia 3310", Manufacturer = "Nokia", Price = 50, ReleaseDate = new DateTime(2014, 9, 1) },
                new Phone { Name = "OnePlus 9", Manufacturer = "OnePlus", Price = 729, ReleaseDate = new DateTime(2019, 3, 23) },
                new Phone { Name = "Moto G Power", Manufacturer = "Motorola", Price = 199, ReleaseDate = new DateTime(2025, 1, 1) },
                new Phone { Name = "Falcon SuperNova iPhone 6 Pink Diamond", Manufacturer = "Falcon", Price = 48500000, ReleaseDate = new DateTime(2004, 1, 1) }
            };
            //3 && 4
            Runner3_4.Run(phones);

            //5
            Runner5.Run(phones);
        }
    }
}
