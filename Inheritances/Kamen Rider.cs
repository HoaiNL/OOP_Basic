using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritances
{
    public class KamenRider
    {
        public string Brand { get; }
        public KamenRider(string brand)
        {
            Brand = brand;
        }

        public void Sound() => Console.WriteLine("Masked Rider fight with evil");
        public virtual void Start() => Console.WriteLine($"{Brand}: starting (base)....");

    }

    public class Showa : KamenRider
    {
        public string Model { get; }

        public Showa(string brand, string model) : base(brand)
        {
            Model = model;
        }

        public override void Start()
        {
            base.Start();
            Console.WriteLine($"{Brand} {Model}: The First Generation!");
        }
    }

    public class Hesei : KamenRider
    {
        public Hesei(string brand) : base(brand) { }
        public override void Start() => Console.WriteLine($"{Brand}: The Second Generation!");
    }

    public class Reiwa : KamenRider
    {
        public Reiwa(string brand) : base(brand) { }
        public override void Start() => Console.WriteLine($"{Brand}: The Third Generation!");
    }

}

