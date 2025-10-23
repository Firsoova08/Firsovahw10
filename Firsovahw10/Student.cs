using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Firsovahw10
{
    public class Student:IPerson
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Group { get; set; }

        public Student(string name, int age, string group)
        {
            Name = name;
            Age = age;
            Group = group;
        }

        public string GetInfo()
        {
            return $"Студент {Name}, {Age} лет, группа {Group}";
        }
    }
}
