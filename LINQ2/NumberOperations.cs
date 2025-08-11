using System;
using System.Linq;

internal class NumberOperations
{
    public static void ShowOperations(int[] numbers1, int[] numbers2)
    {
        //разность
        var difference = numbers1.Except(numbers2);

        //пересечение
        var intersection = numbers1.Intersect(numbers2);

        //объединение
        var union = numbers1.Union(numbers2);

        //без повторений
        var distinct_first = numbers1.Distinct();

        Console.WriteLine("Разность (numbers1 && numbers2):");
        foreach (var num in difference)
            Console.WriteLine(num);

        Console.WriteLine("\nПересечение (общие числа):");
        foreach (var num in intersection)
            Console.WriteLine(num);

        Console.WriteLine("\nОбъединение без дубликатов:");
        foreach (var num in union)
            Console.WriteLine(num);

        Console.WriteLine("\nПервый массив без повторений:");
        foreach (var num in distinct_first)
            Console.WriteLine(num);
    }
}
