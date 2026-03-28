using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment01.Classes
{
    internal class Generic02<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }
       
      
        public void Print(TKey key, TValue value) {

            Key = key;
            Value = value;

            Console.WriteLine($"Key:{key},Value:{value}");

        }
            
         
    }
}
