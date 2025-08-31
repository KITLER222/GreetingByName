using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreetingByName
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите имя");
            string n = Console.ReadLine();

            string greeting =  BuildGreeting(n);
            Console.WriteLine(greeting);
        }

        public static string BuildGreeting(string name)
        {
            return $"Привет, {name}!";
        }
    }
}
