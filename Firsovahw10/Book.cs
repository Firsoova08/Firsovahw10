using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Firsovahw10.Program;

namespace Firsovahw10
{
    internal class Book : IPrintable
    {
    
            public string Title { get; set; }
            public string Author { get; set; }
            public int Year { get; set; }
            public int PageCount { get; set; }
            public Book(string title, string author, int year, int pageCount)
            {
                Title = title;
                Author = author;
                Year = year;
                PageCount = pageCount;
            }
            public void PrintInfo()
            {
                Console.WriteLine($"КНИГА: \"{Title}\"");
                Console.WriteLine($"Автор: {Author}");
                Console.WriteLine($"Год издания: {Year}");
                Console.WriteLine($"Количество страниц: {PageCount}");
                
            }
    }
}
