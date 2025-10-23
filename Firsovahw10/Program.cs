using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace Firsovahw10
{
    internal class Program
    {
        public interface IPrintable
        {
            void PrintInfo();
        }
        //5
        //static async Task<int> GetDataAsync()
        //{
        //    await Task.Delay(2000);
        //    return 42;
        //}
        //static async Task Main()
        //{
        //    Console.WriteLine("Ждём данные...");
        //    int result = await GetDataAsync();
        //    Console.WriteLine("Данные получены!");
        //    Console.WriteLine($"Результат: {result}");
        //}
        //6
        static async Task<List<Student>> LoadStudentsAsync()
        {
            return new List<Student>
            {
                new Student("Денис", 21, "ЮСП-234"),
                new Student("Дмитрий", 19, "ИСП-233"),
                new Student("Валерия", 18, "ИСП-232"),
                new Student("Алиса", 18, "ИСТ-19")
            };
        }

        static async Task Main()
        {
            var students = await LoadStudentsAsync();
            Console.WriteLine("Готово!\n");

            var teachers = new List<Teacher>
            {
                new Teacher { Name = "Иван", Department = "Информатика" },
                new Teacher { Name = "Ольга", Department = "Математика" },
                new Teacher { Name = "Сергей", Department = "Информатика" }
            };

            List<IPerson> all = new List<IPerson>();
            all.AddRange(students);
            all.AddRange(teachers);

            Console.WriteLine("Все люди:");
            foreach (var person in all)
            {
                Console.WriteLine(person.GetInfo());
            }
            Console.WriteLine();
            Console.WriteLine("Студенты старше 20:");
            var oldStudents = all.OfType<Student>().Where(s => s.Age > 20);
            foreach (var s in oldStudents)
            {
                Console.WriteLine(s.GetInfo());
            }
            Console.WriteLine();
            Console.WriteLine("Учителя информатики:");
            var itTeachers = all.OfType<Teacher>().Where(t => t.Department == "Информатика");
            foreach (var t in itTeachers)
            {
                Console.WriteLine(t.GetInfo());
            }
            Console.WriteLine();

            Console.WriteLine("По алфавиту:");
            var sorted = all.OrderBy(p =>
            {
                if (p is Student s) return s.Name;
                return ((Teacher)p).Name;
            });

            foreach (var p in sorted)
            {
                Console.WriteLine(p.GetInfo());
            }
        }
    
       



            static void Main(string[] args)
            {

            //1
            //    var student = new
            //    {
            //        Name = "Алиса Фирсова",
            //        Age = 18,
            //        Group = "ИСП-232"
            //    };
            //    Console.WriteLine("1. Анонимный объект:");
            //    Console.WriteLine($"Имя: {student.Name}");
            //    Console.WriteLine($"Возраст: {student.Age}");
            //    Console.WriteLine($"Группа: {student.Group}");
            //    Console.WriteLine();
            //    var students = new[]
            //    {
            //    new { Name = "Денис Бутов", Age = 21, Group = "ЮСП-234" },
            //    new { Name = "Валерия Алексеева", Age = 18, Group = "ИСП-232" },
            //    new { Name = "Алиса Фирсова", Age = 18, Group = "ИСП-232" },
            //    new { Name = "Андрей Яшин", Age = 20, Group = "ИСП-232" },
            //    new { Name = "Дмитрий Горишний", Age = 19, Group = "ИСП-233" }
            //}.ToList();
            //    Console.WriteLine(new string('-', 45));
            //    Console.WriteLine("| {0,-15} | {1,-5} | {2,-10} |", "Имя", "Возраст", "Группа");
            //    Console.WriteLine(new string('-', 45));

            //    foreach (var s in students)
            //    {
            //        Console.WriteLine("| {0,-15} | {1,-7} | {2,-10} |", s.Name, s.Age, s.Group);
            //    }

            //    Console.WriteLine(new string('-', 45));

            //2
            //List<int> numbers = Enumerable.Range(1, 20).ToList();
            //Console.WriteLine("Исходный список чисел:");
            //Console.WriteLine(string.Join(", ", numbers));
            //List<int> evenNumbers = numbers.FindAll(n => n % 2 == 0);
            //Console.WriteLine("Чётные числа:");
            //Console.WriteLine(string.Join(", ", evenNumbers));
            //List<int> multiplesOfThree = numbers.FindAll(n => n % 3 == 0);
            //Console.WriteLine("Числа, кратные 3:");
            //Console.WriteLine(string.Join(", ", multiplesOfThree));
            //3
            //List<IPrintable> printableItems = new List<IPrintable>
            //{
            //new Book("Преступление и наказание", "Фёдор Достоевский", 1866, 672),
            //new Magazine("Forbes", "Forbes Media", 124, new DateTime(2024, 3, 1)),
            //};
            //foreach (IPrintable item in printableItems)
            //{
            //    item.PrintInfo();
            //}
            //4
            //string[] cities = {
            //"Москва", "Санкт-Петербург", "Новосибирск",
            //"Екатеринбург", "Казань", "Краснодар", "Курск"
            //};
            //foreach (string city in cities)
            //{
            //    Console.WriteLine(city);
            //}
            //var citiesWithK = from city in cities
            //                  where city.StartsWith("К")
            //                  select city;

            //Console.WriteLine("Города на букву 'К':");
            //foreach (string city in citiesWithK)
            //{
            //    Console.WriteLine(city);
            //}
            //var sortedByLength = from city in cities
            //                    where city.StartsWith("К")
            //                    orderby city.Length
            //                    select city;

            //Console.WriteLine("Города на 'К' по длине:");
            //foreach (string city in sortedByLength)
            //{
            //    Console.WriteLine($"{city} ({city.Length} букв)");
            //}
            //var longCities = from city in cities
            //                 where city.Length > 6
            //                 select city;

            //Console.WriteLine("Города длиннее 6 символов:");
            //foreach (string city in longCities)
            //{
            //    Console.WriteLine($"{city} ({city.Length} букв)");
            //}

        }
    }
}
