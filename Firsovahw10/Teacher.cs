using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Firsovahw10
{
   
    public class Teacher : IPerson
    {
        public string Name;
        public string Department;

        public string GetInfo()
        {
            return $"Учитель {Name}, кафедра {Department}";
        }
    }
}
