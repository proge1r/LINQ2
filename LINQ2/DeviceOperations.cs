using System;
using System.Linq;

internal class DeviceOperations
{
    public static void ShowOperations(Device[] devices1, Device[] devices2)
    {
        var manufacturers1 = devices1.Select(d => d.Manufacturer);
        var manufacturers2 = devices2.Select(d => d.Manufacturer);

        var difference = manufacturers1.Except(manufacturers2);
        var intersection = manufacturers1.Intersect(manufacturers2);
        var union = manufacturers1.Union(manufacturers2);
        var distinct_first = manufacturers1.Distinct();



        Console.WriteLine("\nРазность по производителю:");
        foreach (var d in devices1.Where(d => difference.Contains(d.Manufacturer)))
            Console.WriteLine($"{d}");

        Console.WriteLine("\nОбщие производители:");
        foreach (var d in devices1.Where(d => intersection.Contains(d.Manufacturer)))
            Console.WriteLine($"{d}");

        Console.WriteLine("\nОбъединение без дубликатов по производителю:");
        foreach (var m in union)
            Console.WriteLine($"{m}");

        Console.WriteLine("\nПервый массив: Производители без повторений:");
        foreach (var m in distinct_first)
            Console.WriteLine($"{m}");
    }
}
