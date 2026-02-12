using System;
using System.Collections.Generic;
using System.Text;

namespace App.Classes
{
    internal class StorageBox<T>
    {
        private T Item { get; set; }

        public void Store(T item)
        {
            Item = item;
        }

        public T Retrieve()
        {
            return Item;
        }
    }
}
