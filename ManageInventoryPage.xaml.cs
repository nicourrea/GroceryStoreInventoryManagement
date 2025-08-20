using Microsoft.Maui.Controls;
using InventoryAppMaui.Models;

namespace InventoryAppMaui
{
    public partial class ManageInventoryPage : ContentPage
    {
        private InventoryManager _inventoryManager;

        public ManageInventoryPage(InventoryManager inventoryManager)
        {
            InitializeComponent();
            _inventoryManager = inventoryManager;
            DisplayItems();
        }

        private void OnCreateItemClicked(object sender, EventArgs e)
        {
            int id = int.Parse(CreateItemIdEntry.Text);
            string name = CreateItemNameEntry.Text;
            string description = CreateItemDescriptionEntry.Text;
            decimal price = decimal.Parse(CreateItemPriceEntry.Text);
            int quantity = int.Parse(CreateItemQuantityEntry.Text);
            bool isBOGO = CreateItemBOGOSwitch.IsToggled;
            decimal markdownAmount = decimal.Parse(CreateItemMarkdownEntry.Text);

            _inventoryManager.CreateItem(id, name, description, price, quantity, isBOGO, markdownAmount);
            DisplayItems();
        }

        private void OnUpdateItemClicked(object sender, EventArgs e)
        {
            int id = int.Parse(UpdateItemIdEntry.Text);
            string name = UpdateItemNameEntry.Text;
            string description = UpdateItemDescriptionEntry.Text;
            decimal price = decimal.Parse(UpdateItemPriceEntry.Text);
            int quantity = int.Parse(UpdateItemQuantityEntry.Text);
            bool isBOGO = UpdateItemBOGOSwitch.IsToggled;
            decimal markdownAmount = decimal.Parse(UpdateItemMarkdownEntry.Text);

            _inventoryManager.UpdateItem(id, name, description, price, quantity, isBOGO, markdownAmount);
            DisplayItems();
        }

        private void OnDeleteItemClicked(object sender, EventArgs e)
        {
            int id = int.Parse(DeleteItemIdEntry.Text);
            _inventoryManager.DeleteItem(id);
            DisplayItems();
        }

        private void OnRefreshItemsClicked(object sender, EventArgs e)
        {
            DisplayItems();
        }

        private void DisplayItems()
        {
            ItemsDisplayLabel.Text = "";
            foreach (var item in _inventoryManager.GetItems())
            {
                ItemsDisplayLabel.Text += $"{item.Id}. {item.Name} - {item.Description} - ${item.Price} - {item.Quantity} available - BOGO: {item.IsBOGO} - Markdown: ${item.MarkdownAmount}\n";
            }
        }
    }
}
