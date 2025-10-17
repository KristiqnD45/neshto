using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    public class Bird : IEat, IName
    {
        public string Name { get; set; }
        public Bird(string name)
        {
            Name = name;
        }

        public void Eat(string food)
        {
            Console.WriteLine($"Bird -{Name}->{food}");
        }
    }
}
