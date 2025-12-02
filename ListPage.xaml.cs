using System;
using RujoiuMihaiLab7.Models;
using RujoiuMihaiLab7.Data;
namespace RujoiuMihaiLab7
{
    public partial class ListPage : ContentPage
    {
        public ListPage()
        {
            InitializeComponent();
        }

        // ---------- buton Save (salvează lista de cumpărături) ----------
        async void OnSaveButtonClicked(object sender, EventArgs e)
        {
            var slist = (ShopList)BindingContext;
            slist.Date = DateTime.UtcNow;
            Shop selectedShop = (ShopPicker.SelectedItem as Shop);
            slist.ShopID = selectedShop.ID;
            await App.Database.SaveShopListAsync(slist);
            await Navigation.PopAsync();
        }

        // ---------- buton Delete (șterge lista de cumpărături) ----------
        async void OnDeleteButtonClicked(object sender, EventArgs e)
        {
            var slist = (ShopList)BindingContext;

            await App.Database.DeleteShopListAsync(slist);
            await Navigation.PopAsync();
        }

        // ---------- buton Add/Choose Item to buy ----------
        async void OnChooseButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ProductPage((ShopList)BindingContext)
            {
                BindingContext = new Product()
            });
        }

        // ---------- buton Delete Item (cerința de laborator) ----------
        async void OnDeleteItemButtonClicked(object sender, EventArgs e)
        {
            var slist = (ShopList)BindingContext;

            // produsul selectat în ListView
            var product = listView.SelectedItem as Product;
            if (product == null)
            {
                await DisplayAlert("Atenție",
                                   "Mai întâi selectează un produs din listă.",
                                   "OK");
                return;
            }

            // șterge legătura dintre lista curentă și produsul selectat
            await App.Database.DeleteListProductAsync(slist.ID, product.ID);

            // reîncarcă produsele din lista curentă
            listView.ItemsSource = await App.Database.GetListProductsAsync(slist.ID);
        }

        // ---------- când se deschide pagina ----------
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            var items = await App.Database.GetShopsAsync();
            ShopPicker.ItemsSource = (System.Collections.IList)items;
            ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");
            var shopl = (ShopList)BindingContext;
            listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
        }
    }
}
