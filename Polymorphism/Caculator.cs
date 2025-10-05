using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    public class Caculator
    {
        public int Add(int x, int y) => x + y;

        public int Add(int x) => x + 1;

        public double Add(double x, double y) => x + y;
    }
}
