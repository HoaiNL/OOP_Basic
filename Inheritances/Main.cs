using System;
using System.Collections.Generic;
using Inheritances;
using static Inheritances.Showa;

public class Program
{
    public static void Main(string[] args)
    {
        // 1) Dùng trực tiếp base class
        var myKamenRider = new KamenRider("Ichigo");
        myKamenRider.Sound();
        myKamenRider.Start();

        Console.WriteLine();

        // 2) Đa hình qua danh sách base type
        List<KamenRider> garage = new()
        {
            new KamenRider("Nigou"),
            new Showa("Showa", "X"),
            new Hesei("Ryuki"),
            new Reiwa("Zero-One")
        };

        foreach (var r in garage)
        {
            r.Start();  // runtime polymorphism: gọi đúng override theo từng object
        }
    }
}
