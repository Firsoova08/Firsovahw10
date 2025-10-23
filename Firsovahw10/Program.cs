namespace Firsovahw10
{
    internal class Program
    {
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
            List<int> numbers = Enumerable.Range(1, 20).ToList();
            Console.WriteLine("Исходный список чисел:");
            Console.WriteLine(string.Join(", ", numbers));
            List<int> evenNumbers = numbers.FindAll(n => n % 2 == 0);
            Console.WriteLine("Чётные числа:");
            Console.WriteLine(string.Join(", ", evenNumbers));
            List<int> multiplesOfThree = numbers.FindAll(n => n % 3 == 0);
            Console.WriteLine("Числа, кратные 3:");
            Console.WriteLine(string.Join(", ", multiplesOfThree));
        }
    }
}
