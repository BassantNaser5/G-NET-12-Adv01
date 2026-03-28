using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment01.Complete_Example
{
    internal class Cache<TKey, TValue>

        
    {

        private class CacheItem
        {
            public TKey Key;
            public TValue Value;
            public DateTime ExpirationTime;
        }

        private List <CacheItem> items = new();


        //Add
        public void Add(TKey key ,TValue value ,int timeBySeconds)
        {
            items.Add(new CacheItem
            {
                Key = key,
                Value = value,
                ExpirationTime = DateTime.Now.AddSeconds(timeBySeconds)
            });


        }


        // Get
        public TValue Get(TKey key)
        {
            var item = items.Find(i => i.Key.Equals(key));

            if (item == null)
                return default;

            if (DateTime.Now > item.ExpirationTime)
            {
                items.Remove(item);
                return default;
            }

            return item.Value;
        }

        // Contains
        public bool Contains(TKey key)
        {
            var item = items.Find(i => i.Key.Equals(key));
            if(item == null)
                return false;
            else if (DateTime.Now > item.ExpirationTime) {
                return false; 
            }
            return true;
        
        }

        // Remove
        public void Remove(TKey key)
        {
            var item = items.Find(i => i.Key.Equals(key));

            items.Remove(item);
        }

    }
}
