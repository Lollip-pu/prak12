using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2
{
    class ProgramConfig
    {
        public const string Version = "1.0";
        public const string DeveloperName = "Иванов И.И.";
         public static void PrintProgramInfo()
        {
            Console.WriteLine("~Информация о программе~");
            Console.WriteLine($"Версия программы: {Version}");
            Console.WriteLine($"Имя разработчика: {DeveloperName}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)

        {
            ProgramConfig.PrintProgramInfo();

        }
    }
}
