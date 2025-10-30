using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace УП_Тема_2
{
    internal class Class1
    {
        public string Имя {get; set;}
        public string Почта {get; set;}
        public int Возраст {get; set;}

        public void w()
        {
            Console.WriteLine($"Имя: {Имя}");
            Console.WriteLine($"Электронная почта: {Почта}");
            Console.WriteLine($"Возраст: {Возраст}");
        }
    }
}