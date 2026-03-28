using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment01.Classes
{
    internal class SafeList <T>
    {
        T [] Values {  get; set; }

        bool hasValue;

        public SafeList(T[] values)
        {
            Values = values ?? Array.Empty<T>();
        }

             public T this[int index]
        {
            get
            {
                if (index >= 0 && index < Values.Length)
                {
                    return Values[index];
                }
                else
                {
                    return default(T); // Return default value when index is invalid
                }
            }
        }
        
    }
}
