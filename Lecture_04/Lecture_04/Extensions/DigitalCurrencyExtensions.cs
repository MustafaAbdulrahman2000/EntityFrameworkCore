namespace Lecture_04.Extensions;

public static class DigitalCurrencyExtensions
{
    public static void PrintItems<T>(this IEnumerable<T> source)
    {
        foreach (var item in source)
            item.Print();
    }

    public static void Print<T>(this T item)
    {
        Console.WriteLine(item);
    }
}
