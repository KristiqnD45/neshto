using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    public class Human : IEat, IName
    {
        public string Name { get; set; }
        public Human(string name) 
        { 
            this.Name = name;
        }

        public void Eat(string food)
        {
            Console.WriteLine($"Human-{Name}->{food}");
        }
    }
}
