using Abstraction;

class Progam
{
    public static void Main(string[] args)
    {
        List<Shape> shapes = new() {
         new Circle(5), new Rectangle(4, 6)

        };
        foreach ( var s in shapes)
        {
            s.ShowInfo();
            Console.WriteLine($"Area: {s.Area()}");
            Console.WriteLine($"Perimater: {s.Permeter()}");
            Console.WriteLine();
        }
    }
}