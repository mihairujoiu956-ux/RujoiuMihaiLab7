using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;
using Plugin.LocalNotification; 
using RujoiuMihaiLab7.Models;


namespace RujoiuMihaiLab7;

public partial class ShopPage : ContentPage
{
    public ShopPage()
    {
        InitializeComponent();
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.DeleteShopAsync(shop); // Acum va merge metoda
        await Navigation.PopAsync();
    }

    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        var address = shop.Address; // Asigura-te ca in Shop.cs ai "Address"

        try
        {
            var locations = await Geocoding.GetLocationsAsync(address);

            // CORECTAT: Textul pe o singura linie
            var options = new MapLaunchOptions { Name = "Magazinul meu preferat" };

            var shoplocation = locations?.FirstOrDefault();
            var myLocation = await Geolocation.GetLocationAsync();

            // Pentru testare pe Windows, poti decomenta linia de mai jos:
            // var myLocation = new Location(46.7731, 23.6213);

            if (myLocation != null && shoplocation != null)
            {
                var distance = myLocation.CalculateDistance(shoplocation, DistanceUnits.Kilometers);

                if (distance < 5)
                {
                    var request = new NotificationRequest
                    {
                        NotificationId = 100,
                        Title = "Ai de facut cumparaturi in apropiere!",
                        Description = address,
                        Schedule = new NotificationRequestSchedule
                        {
                            NotifyTime = DateTime.Now.AddSeconds(1)
                        }
                    };
                    await LocalNotificationCenter.Current.Show(request);
                }

                await Map.OpenAsync(shoplocation, options);
            }
            else
            {
                // Fallback: incercam sa deschidem harta doar cu locatia magazinului
                if (shoplocation != null)
                    await Map.OpenAsync(shoplocation, options);
                else
                    await DisplayAlert("Eroare", "Locația nu a putut fi găsită.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", $"A apărut o problemă: {ex.Message}", "OK");
        }
    }
}