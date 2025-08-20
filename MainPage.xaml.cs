using Microsoft.Maui.Controls;
using InventoryAppMaui.Models;

namespace InventoryAppMaui
{
    public partial class MainPage : ContentPage
    {
        private InventoryManager _inventoryManager;
        private Shop _shop;

        public MainPage()
        {
            InitializeComponent();
            _inventoryManager = new InventoryManager();
            _shop = new Shop(_inventoryManager);
        }

        private async void OnManageInventoryClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ManageInventoryPage(_inventoryManager));
        }

        private async void OnShopClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ShopPage(_shop));
        }

        private async void OnConfigurationClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ConfigurationPage());
        }
    }
}
