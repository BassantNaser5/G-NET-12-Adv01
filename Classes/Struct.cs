using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment01.Classes
{
    internal class Struct <T> where T : struct
    {
        T Value { get; set; }

    }
}
