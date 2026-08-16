using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorckGlobalCounter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Глобальный Счётчик ===");
            Console.WriteLine($"До создания: {CounterObject.GetInstanceCount()}");

            CounterObject a = new CounterObject("Alpha");
            Console.WriteLine(a.GetInfo());

            CounterObject b = new CounterObject("Beta");
            Console.WriteLine(b.GetInfo());

            CounterObject g = new CounterObject("Gamma");
            Console.WriteLine(g.GetInfo());

            Console.WriteLine();
            Console.WriteLine($"Итого создано объектов: {CounterObject.GetInstanceCount()}");
        }
    }
}
