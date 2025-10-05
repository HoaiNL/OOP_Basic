using Polymorphism;

class Program
{
    static void Main()
    {
        var calc = new Caculator();
        Console.WriteLine(calc.Add(2, 3));
        Console.WriteLine(calc.Add(1));
        Console.WriteLine(calc.Add(1.1, 4.5));
    }
}