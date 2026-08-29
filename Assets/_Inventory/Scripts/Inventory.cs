using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace _Inventory
{
    public class Inventory
    {
        private List<Item> _items = new();

        public Inventory(int maxSize)
        {
            MaxSize = maxSize;
        }

        public IReadOnlyList<Item> Items => _items;
        public int CurrentSize => _items.Count;
        public int MaxSize { get; }

        public void Add(Item item)
        {
            if (CurrentSize + 1 > MaxSize)
                return;

            _items.Add(item);
        }

        public List<Item> GetItemsBy(string name, int count)
        {
            List<Item> takedItems = _items.Where(item => item.Name == name)
                .Take(count)
                .ToList();

            foreach (Item item in takedItems)
            {
                _items.Remove(item);
            }

            return takedItems;
        }

        public void Print()
        {
            Debug.Log("<color=cyan>Items in Inventory:</color>");

            IEnumerable<IGrouping<string, Item>> groups = _items.GroupBy(item => item.Name);
            foreach (IGrouping<string, Item> group in groups)
            {
                Debug.Log($"<color=cyan>{group.Key} : {group.Count()}</color>");
            }
        }
    }

    public class Item
    {
        public Item(string name)
        {
            Name = name;
        }

        public string Name { get; }
    }
}