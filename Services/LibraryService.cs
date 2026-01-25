using System;
using System.Collections.Generic;
using ConsoleApp4.Models;
using ConsoleApp4.CustomExceptions;

namespace ConsoleApp4.Services
{
    public class LibraryService
    {
        private List<Item> _items = new();

        public void AddItem(Item item)
        {
            foreach (var existingItem in _items)
            {
                if (existingItem.Title == item.Title &&
                    existingItem.Publisher == item.Publisher &&
                    existingItem.PublicationYear == item.PublicationYear)
                {
                    throw new DuplicateEntryException("Item already exists in the library.");
                }
            }

            _items.Add(item);
            Console.WriteLine($"Item added successfully: {item.Title}");
        }

        public void DisplayAllItems()
        {
            if (_items.Count == 0)
            {
                Console.WriteLine("No items in the library.");
                return;
            }

            foreach (var item in _items)
            {
                item.DisplayInfo();
            }
        }
    }
}
