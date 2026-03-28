using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment01.Classes
{
    internal class Generic01<T>
    {
        public T item { get; set; }

        public void Get(T item)
        {
            Console.WriteLine(item);
        }
    }
}
