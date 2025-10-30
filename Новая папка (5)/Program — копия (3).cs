using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4
{
    class Book
    {
        private readonly string isbn;
        private string name;
        private string author;
        public Book(string isbn, string name, string author)
        {
            this.isbn = isbn;
            this.name = name;
            this.author = author;
        }
        public string ISBN => isbn;
        public string Name { get => name; set {
                if (string.IsNullOrEmpty(value))
                    Console.WriteLine("Строка не может быть пустой или null.");
                name = value;
            } }
        public string Author { get => author; set
            {
                if (string.IsNullOrEmpty(value))
                    Console.WriteLine("Строка не может быть пустой или null.");
                author = value;
            } }
        public void Info() {
            Console.WriteLine($"{isbn}");
            Console.WriteLine($"Название: {name}");
            Console.WriteLine($"Фвтор: {author}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book("26-376272872", "Преступление и наказание", "Фёдор Михайлович Достоевский");
                book.Info();
            book.Name = "Мфстер и Маргарита";
            book.Author = "Михаил Булгаков";
            Console.WriteLine(book);
        }
    }
}
