using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Storage;

namespace InventoryAppMaui.Models
{
    public class Shop
    {
        private InventoryManager _inventoryManager;
        private Dictionary<string, List<Item>> _carts;
        private string _currentCart;

        public Shop(InventoryManager inventoryManager)
        {
            _inventoryManager = inventoryManager;
            _carts = new Dictionary<string, List<Item>>();
            _currentCart = "Default";
            _carts[_currentCart] = new List<Item>();
        }

        public void AddToCart(int itemId, int quantity)
        {
            var item = _inventoryManager.GetItems().FirstOrDefault(i => i.Id == itemId && i.Quantity >= quantity);
            if (item != null)
            {
                _carts[_currentCart].Add(new Item
                {
                    Id = item.Id,
                    Name = item.Name,
                    Description = item.Description,
                    Price = item.Price,
                    Quantity = quantity,
                    MarkdownAmount = item.MarkdownAmount,
                    IsBOGO = item.IsBOGO
                });
                item.Quantity -= quantity;
            }
        }

        public void RemoveFromCart(int itemId)
        {
            var cartItem = _carts[_currentCart].FirstOrDefault(i => i.Id == itemId);
            if (cartItem != null)
            {
                var inventoryItem = _inventoryManager.GetItems().FirstOrDefault(i => i.Id == itemId);
                if (inventoryItem != null)
                {
                    inventoryItem.Quantity += cartItem.Quantity;
                }
                _carts[_currentCart].Remove(cartItem);
            }
        }

        public decimal Checkout()
        {
            decimal subtotal = 0;
            foreach (var item in _carts[_currentCart])
            {
                int chargeableQuantity = item.IsBOGO ? (item.Quantity / 2) + (item.Quantity % 2) : item.Quantity;
                subtotal += (item.Price - item.MarkdownAmount) * chargeableQuantity;
            }

            string taxRateStr = Preferences.Get("TaxRate", "0");
            decimal taxRate = decimal.Parse(taxRateStr);
            decimal taxes = subtotal * (taxRate / 100);
            decimal total = subtotal + taxes;

            _carts[_currentCart].Clear(); // Clear the current cart after checkout
            return total;
        }

        public string GetItemizedReceipt()
        {
            decimal subtotal = 0;
            var receipt = "Itemized Receipt:\n";

            foreach (var item in _carts[_currentCart])
            {
                decimal itemPrice = item.Price - item.MarkdownAmount;
                int chargeableQuantity = item.IsBOGO ? (item.Quantity / 2) + (item.Quantity % 2) : item.Quantity;
                subtotal += itemPrice * chargeableQuantity;
                receipt += $"{item.Name} - {chargeableQuantity} @ ${itemPrice} each\n";
            }

            string taxRateStr = Preferences.Get("TaxRate", "0");
            decimal taxRate = decimal.Parse(taxRateStr);
            decimal taxes = subtotal * (taxRate / 100);
            decimal total = subtotal + taxes;

            receipt += $"Subtotal: ${subtotal:F2}\n";
            receipt += $"Taxes ({taxRate}%): ${taxes:F2}\n";
            receipt += $"Total: ${total:F2}\n";

            _carts[_currentCart].Clear(); // Clear the current cart after generating the receipt
            return receipt;
        }

        public List<Item> GetCartItems()
        {
            return _carts[_currentCart];
        }

        public void CreateCart(string cartName)
        {
            if (!_carts.ContainsKey(cartName))
            {
                _carts[cartName] = new List<Item>();
            }
        }

        public void SwitchCart(string cartName)
        {
            if (_carts.ContainsKey(cartName))
            {
                _currentCart = cartName;
            }
        }

        public void DeleteCart(string cartName)
        {
            if (_carts.ContainsKey(cartName) && cartName != _currentCart)
            {
                _carts.Remove(cartName);
            }
        }

        public List<string> GetCartNames()
        {
            return _carts.Keys.ToList();
        }
    }
}
