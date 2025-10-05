using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
    public abstract class Shape
    {
        public abstract double Area();
        public abstract double Permeter();

        public void ShowInfo()
        {
            Console.WriteLine("This is a shape");
        }
    }

    public class Circle : Shape
    {
        private double Radius;
        public Circle(double r) { Radius = r; }

        public override double Area() => Math.PI * Radius * Radius;

        public override double Permeter() => 2 * Math.PI * Radius;
    }

    public class Rectangle : Shape
    {
        private double Width, Height;
        public Rectangle(double w, double h) { Width = w; Height = h; }

        public override double Area() => Width * Height;

        public override double Permeter() => 2 * (Width * Height);
    }
}
