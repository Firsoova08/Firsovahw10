using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Firsovahw10.Program;

namespace Firsovahw10
{
    internal class Magazine : IPrintable
    {
        public string Title { get; set; }
        public string Publisher { get; set; }
        public int IssueNumber { get; set; }
        public DateTime ReleaseDate { get; set; }
        public Magazine(string title, string publisher, int issueNumber, DateTime releaseDate)
        {
            Title = title;
            Publisher = publisher;
            IssueNumber = issueNumber;
            ReleaseDate = releaseDate;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"ЖУРНАЛ: \"{Title}\"");
            Console.WriteLine($"Издатель: {Publisher}");
            Console.WriteLine($"Номер выпуска: {IssueNumber}");
            Console.WriteLine($"Дата выхода: {ReleaseDate:dd.MM.yyyy}");
        }

    }
}
