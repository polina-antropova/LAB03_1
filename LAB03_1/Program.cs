namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите первое число:");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Введите второе число:");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine($"Сумма: {a + b}");
            Console.WriteLine($"Разность{a - b}");
        }
    }
}
