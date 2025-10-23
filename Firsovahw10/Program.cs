namespace Firsovahw10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var student = new
            {
                Name = "Алиса Фирсова",
                Age = 18,
                Group = "ИСП-232"
            };
            Console.WriteLine("1. Анонимный объект:");
            Console.WriteLine($"Имя: {student.Name}");
            Console.WriteLine($"Возраст: {student.Age}");
            Console.WriteLine($"Группа: {student.Group}");
            Console.WriteLine();
            var students = new[]
            {
            new { Name = "Денис Бутов", Age = 21, Group = "ЮСП-234" },
            new { Name = "Валерия Алексеева", Age = 18, Group = "ИСП-232" },
            new { Name = "Алиса Фирсова", Age = 18, Group = "ИСП-232" },
            new { Name = "Андрей Яшин", Age = 20, Group = "ИСП-232" },
            new { Name = "Дмитрий Горишний", Age = 19, Group = "ИСП-233" }
        }.ToList();
            Console.WriteLine(new string('-', 45));
            Console.WriteLine("| {0,-15} | {1,-5} | {2,-10} |", "Имя", "Возраст", "Группа");
            Console.WriteLine(new string('-', 45));

            foreach (var s in students)
            {
                Console.WriteLine("| {0,-15} | {1,-7} | {2,-10} |", s.Name, s.Age, s.Group);
            }

            Console.WriteLine(new string('-', 45));
        }
    }
}
