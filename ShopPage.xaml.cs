using Microsoft.Maui.Controls;
using InventoryAppMaui.Models;
using System;

namespace InventoryAppMaui
{
    public partial class ShopPage : ContentPage
    {
        private Shop _shop;

        public ShopPage(Shop shop)
        {
            InitializeComponent();
            _shop = shop;
            LoadCartPicker();
        }

        private void LoadCartPicker()
        {
            CartPicker.ItemsSource = _shop.GetCartNames();
        }

        private void OnCreateCartClicked(object sender, EventArgs e)
        {
            string cartName = NewCartNameEntry.Text;
            if (!string.IsNullOrEmpty(cartName))
            {
                _shop.CreateCart(cartName);
                LoadCartPicker();
                DisplayAlert("Success", $"Cart '{cartName}' created.", "OK");
            }
            else
            {
                DisplayAlert("Error", "Cart name cannot be empty.", "OK");
            }
        }

        private void OnCartPickerSelectedIndexChanged(object sender, EventArgs e)
        {
            if (CartPicker.SelectedIndex >= 0)
            {
                string selectedCart = CartPicker.Items[CartPicker.SelectedIndex];
                _shop.SwitchCart(selectedCart);
                UpdateCartDisplay();
            }
        }

        private void OnDeleteCartClicked(object sender, EventArgs e)
        {
            if (CartPicker.SelectedIndex >= 0)
            {
                string selectedCart = CartPicker.Items[CartPicker.SelectedIndex];
                _shop.DeleteCart(selectedCart);
                LoadCartPicker();
                DisplayAlert("Success", $"Cart '{selectedCart}' deleted.", "OK");
                UpdateCartDisplay();
            }
            else
            {
                DisplayAlert("Error", "No cart selected.", "OK");
            }
        }

        private void OnAddToCartClicked(object sender, EventArgs e)
        {
            if (int.TryParse(AddItemIdEntry.Text, out int itemId) && int.TryParse(AddItemQuantityEntry.Text, out int quantity))
            {
                _shop.AddToCart(itemId, quantity);
                UpdateCartDisplay();
            }
            else
            {
                DisplayAlert("Error", "Invalid input for Item ID or Quantity.", "OK");
            }
        }

        private void OnRemoveFromCartClicked(object sender, EventArgs e)
        {
            if (int.TryParse(RemoveItemIdEntry.Text, out int itemId))
            {
                _shop.RemoveFromCart(itemId);
                UpdateCartDisplay();
            }
            else
            {
                DisplayAlert("Error", "Invalid input for Item ID.", "OK");
            }
        }

        private void OnViewCartClicked(object sender, EventArgs e)
        {
            UpdateCartDisplay();
        }

        private void OnCheckoutClicked(object sender, EventArgs e)
        {
            var receipt = _shop.GetItemizedReceipt();
            CartDisplayLabel.Text = "Checkout complete.";
            TotalPriceLabel.Text = "$0.00";
            ReceiptLabel.Text = receipt;
            UpdateCartDisplay();
        }

        private void UpdateCartDisplay()
        {
            CartDisplayLabel.Text = "";
            decimal totalPrice = 0;
            foreach (var item in _shop.GetCartItems())
            {
                decimal itemPrice = item.Price - item.MarkdownAmount;
                int displayQuantity = item.Quantity;
                CartDisplayLabel.Text += $"{item.Name} - {displayQuantity} @ ${itemPrice}\n";
                int chargeableQuantity = item.IsBOGO ? (item.Quantity / 2) + (item.Quantity % 2) : item.Quantity;
                totalPrice += itemPrice * chargeableQuantity;
            }
            TotalPriceLabel.Text = $"${totalPrice:F2}";
        }
    }
}
