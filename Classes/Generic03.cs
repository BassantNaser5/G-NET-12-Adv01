using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment01.Classes
{
    internal class Generic03
    {
        //Q4
        public static void Swap<T>(ref T x, ref T y)
        {
            T temp = x;
            x = y;
            y = temp;
        }


        //Q5
        public static T FindMax<T>(T[] arr) where T : IComparable<T>
        {
            T i = arr[0];
            foreach (T item in arr)
            {
                if (item.CompareTo(i) > 0)
                    i = item;

                break;
            }
            return i;
        }

      
    }
        
    
}
