using Assignment01.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment01.Classes
{
    internal class Implement : IInterface
    {
        public void print()
        {
            Console.WriteLine("Interface Implementation");
        }
    }
}
