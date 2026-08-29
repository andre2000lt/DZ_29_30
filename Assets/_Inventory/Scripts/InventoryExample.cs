using System.Collections.Generic;
using UnityEngine;

namespace _Inventory
{
    public class InventoryExample : MonoBehaviour
    {
        private Inventory _inventory;

        private void Awake()
        {
            _inventory = new Inventory(9);

            _inventory.Add(new Item("Sword"));
            _inventory.Add(new Item("Book"));
            _inventory.Add(new Item("Sword"));
            _inventory.Add(new Item("Pen"));
            _inventory.Add(new Item("Pen"));
            _inventory.Add(new Item("Sword"));
            _inventory.Add(new Item("Book"));
            _inventory.Add(new Item("Book"));
            _inventory.Add(new Item("Book"));
            _inventory.Add(new Item("Book"));
            _inventory.Add(new Item("Book"));
            _inventory.Add(new Item("Book"));
            _inventory.Add(new Item("Book"));


            _inventory.Print();

            List<Item> takenItems = _inventory.GetItemsBy("Sword", 2);
            Debug.Log($"Taken Items: {takenItems.Count}");

            _inventory.Print();
        }
    }
}