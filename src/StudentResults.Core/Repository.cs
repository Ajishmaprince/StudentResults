using System;
using System.Collections.Generic;

namespace StudentResults.Core
{
    public class Repository<T>
    {
        private List<T> items = new List<T>();

        public event Action<T>? ItemAdded;

        public void Add(T item)
        {
            items.Add(item);
            ItemAdded?.Invoke(item);
        }

        public void Remove(T item)
        {
            items.Remove(item);
        }

        public List<T> GetAll()
        {
            return new List<T>(items);
        }
    }
}