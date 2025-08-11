using System;
using System.Collections.Generic;
using System.Linq;
using PhoneApp.Models;

namespace PhoneApp.Services
{
    public static class PhoneStatisticsService
    {
        public static IEnumerable<(string? Manufacturer, int Count)> GetPhonesByManufacturer(Phone[] phones) =>
            phones.GroupBy(p => p.Manufacturer)
                  .Select(g => (g.Key, g.Count()));

        public static IEnumerable<(string? Model, int Count)> GetPhonesByModel(Phone[] phones) =>
            phones.GroupBy(p => p.Name)
                  .Select(g => (g.Key, g.Count()));

        public static IEnumerable<(int Year, int Count)> GetPhonesByYear(Phone[] phones) =>
            phones.GroupBy(p => p.ReleaseDate.Year)
                  .Select(g => (g.Key, g.Count()))
                  .OrderBy(g => g.Key);
    }
}
