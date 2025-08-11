using System;
using System.Linq;
using PhoneApp.Models;

namespace PhoneApp.Services
{
    public static class PhoneService
    {
        public static int CountPhones(Phone[] phones) =>
            phones.Length;

        public static int CountPriceGreaterThan(Phone[] phones, decimal price) =>
            phones.Count(p => p.Price > price);

        public static int CountPriceInRange(Phone[] phones, decimal min, decimal max) =>
            phones.Count(p => p.Price >= min && p.Price <= max);

        public static int CountByManufacturer(Phone[] phones, string manufacturer) =>
            phones.Count(p => p.Manufacturer == manufacturer);

        public static Phone GetMinPricePhone(Phone[] phones) =>
            phones.OrderBy(p => p.Price).First();

        public static Phone GetMaxPricePhone(Phone[] phones) =>
            phones.OrderByDescending(p => p.Price).First();

        public static Phone GetOldestPhone(Phone[] phones) =>
            phones.OrderBy(p => p.ReleaseDate).First();

        public static Phone GetNewestPhone(Phone[] phones) =>
            phones.OrderByDescending(p => p.ReleaseDate).First();

        public static decimal GetAveragePrice(Phone[] phones) =>
            phones.Average(p => p.Price);



    }
}
