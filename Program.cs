using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week3_1_PropertiesExample2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Location l = new Location();
            l.X = 5;
            l.Y = 15;

            Console.WriteLine(l.X);
            Console.WriteLine(l.Y);
            Console.Read();
        }
    }
}
