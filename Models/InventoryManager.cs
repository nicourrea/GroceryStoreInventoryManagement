using System.Collections.Generic;
using System.Linq;

namespace InventoryAppMaui.Models
{
    public class InventoryManager
    {
        private List<Item> _items;

        public InventoryManager()
        {
            _items = new List<Item>();
        }

        public void CreateItem(int id, string name, string description, decimal price, int quantity, bool isBOGO, decimal markdownAmount)
        {
            if (_items.Any(i => i.Id == id))
            {
                Console.WriteLine("An item with this ID already exists.");
                return;
            }

            var item = new Item
            {
                Id = id,
                Name = name,
                Description = description,
                Price = price,
                Quantity = quantity,
                IsBOGO = isBOGO,
                MarkdownAmount = markdownAmount
            };
            _items.Add(item);
        }

        public List<Item> GetItems()
        {
            return _items;
        }

        public void UpdateItem(int id, string name, string description, decimal price, int quantity, bool isBOGO, decimal markdownAmount)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            if (item != null)
            {
                item.Name = name;
                item.Description = description;
                item.Price = price;
                item.Quantity = quantity;
                item.IsBOGO = isBOGO;
                item.MarkdownAmount = markdownAmount;
            }
        }

        public void DeleteItem(int id)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            if (item != null)
            {
                _items.Remove(item);
            }
        }
    }
}
