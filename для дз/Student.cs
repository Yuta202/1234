using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace для_дз
{
    internal class Student
    {
        private string name;
        private int age;
        public string Name
        {
            get { return name; }
            set { name = value; }

        }
        public int Age
        {
            get { return age; }
            set {
                  if (value< 0 || value> 100)
                  {
                    age = value;
                  }
                else
                {
                    Console.WriteLine("Ошибка. Возраст должен быть от 1 до 100.");
                }
            }
        }
      
        public void introduce()
        {
            Console.WriteLine($"Привет! я {name}, мне {age} лет.");
        }
    }
}
