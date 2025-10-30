using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5
{
    class Settings
    {
        private static readonly string config = @"C:\App\config\settings.son";
        public static void ConfigPath()
        {
            Console.WriteLine($"Путь к файлу конфигурации: {config}");
        }
        public static string GetConfig()
        {
            return config;
        }
        public static string Config => config;
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Settings.ConfigPath();
           

        }
    }
}
