using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3
{
    class ObjectCounter
    {
        private static int count = 0;

        public ObjectCounter()
        {
            count++;
        }

        public static void DisplayCount()
        {
            Console.WriteLine($"Количество созданных объектов: {count}");
        }

        public static int GetCount()
        {
            return count;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            ObjectCounter.DisplayCount(); 

            ObjectCounter obj1 = new ObjectCounter();
            ObjectCounter obj2 = new ObjectCounter();

            ObjectCounter.DisplayCount();
        }
    }
}
