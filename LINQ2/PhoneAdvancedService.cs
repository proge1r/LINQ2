using System.Collections.Generic;
using System.Linq;
using PhoneApp.Models;

namespace PhoneApp.Services
{
    public static class PhoneAdvancedService
    {
        public static IEnumerable<Phone> GetTopExpensivePhones(Phone[] phones, int count = 5) =>
            phones.OrderByDescending(p => p.Price).Take(count);

        public static IEnumerable<Phone> GetTopCheapPhones(Phone[] phones, int count = 5) =>
            phones.OrderBy(p => p.Price).Take(count);

        public static IEnumerable<Phone> GetOldestPhones(Phone[] phones, int count = 3) =>
            phones.OrderBy(p => p.ReleaseDate).Take(count);

        public static IEnumerable<Phone> GetNewestPhones(Phone[] phones, int count = 3) =>
            phones.OrderByDescending(p => p.ReleaseDate).Take(count);
    }
}
