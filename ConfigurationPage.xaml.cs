using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace InventoryAppMaui
{
    public partial class ConfigurationPage : ContentPage
    {
        private const string TaxRateKey = "TaxRate"; // stored as string using invariant culture

        public ConfigurationPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Load saved value (default to empty)
            var saved = Preferences.Get(TaxRateKey, string.Empty);
            TaxRateEntry.Text = saved;

            // Hide confirmation on enter
            if (ConfirmationLabel != null)
                ConfirmationLabel.IsVisible = false;
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            var text = TaxRateEntry?.Text?.Trim();

            if (string.IsNullOrEmpty(text))
            {
                await DisplayAlert("Error", "Please enter a tax rate.", "OK");
                return;
            }

            // Parse using invariant culture so "1.25" is always valid
            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var taxRate))
            {
                // Save as string using invariant culture
                Preferences.Set(TaxRateKey, taxRate.ToString(CultureInfo.InvariantCulture));

                // Flash confirmation
                if (ConfirmationLabel != null)
                {
                    ConfirmationLabel.IsVisible = true;
                    await Task.Delay(1500);
                    ConfirmationLabel.IsVisible = false;
                }
            }
            else
            {
                await DisplayAlert("Error", "Invalid tax rate. Please enter a valid number (e.g., 7.5).", "OK");
            }
        }
    }
}