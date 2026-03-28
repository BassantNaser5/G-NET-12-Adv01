using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment01.Classes
{
    public class Client <T> where T : Human ,new()
    {
        public void printClient(string Name)
        {
            T obj = new T() ; 
            obj.name = Name; 
            Console.WriteLine($"Hello {obj.name}");
        }
    }
}
