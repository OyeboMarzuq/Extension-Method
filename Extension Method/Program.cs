using ExtensionMethods;

namespace ExtensionMethods
{
    public static class IntExtensions
    {
        public static bool IsGreaterThan(this int first, int second)
        {
            return first > second;
        }
    }
}

class Program
{
    static void Main()
    {
        int a = 10;
        int b = 5;

        bool result = a.IsGreaterThan(b);
        Console.WriteLine($"{a} is greater than {b}: {result}");
    }
}
