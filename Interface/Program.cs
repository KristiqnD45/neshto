using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Interface
{
    public class Program
    {
        static void Main(string[] args)
        {
            string name, food;
            Console.WriteLine("Vavedi danni za human");
             name = Console.ReadLine();
             food = Console.ReadLine();
            Human human = new Human(name);
            human.Eat(food);
            Console.WriteLine("Vavedi danni za bird ");
            name = Console.ReadLine();
            food = Console.ReadLine();
            Bird bird = new Bird(name);
            bird.Eat(food);
        }
    }
}
