using System;
using System.Collections.Generic;
using RujoiuMihaiLab7.Models;

namespace RujoiuMihaiLab7
{
    public partial class ProductPage : ContentPage
    {
        // lista de cump?r?turi curent?
        private ShopList sl;

        // constructor f?r? parametri (dac? ai nevoie de el)
        public ProductPage()
        {
            InitializeComponent();
        }

        // constructorul folosit când vii cu un ShopList
        public ProductPage(ShopList slist)
        {
            InitializeComponent();
            sl = slist;
        }

        async void OnSaveButtonClicked(object sender, EventArgs e)
        {
            var product = (Product)BindingContext;
            await App.Database.SaveProductAsync(product);
            listView.ItemsSource = await App.Database.GetProductsAsync();
        }

        async void OnDeleteButtonClicked(object sender, EventArgs e)
        {
            var product = listView.SelectedItem as Product;
            if (product != null)
            {
                await App.Database.DeleteProductAsync(product);
                listView.ItemsSource = await App.Database.GetProductsAsync();
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            listView.ItemsSource = await App.Database.GetProductsAsync();
        }

        async void OnAddButtonClicked(object sender, EventArgs e)
        {
            if (listView.SelectedItem != null && sl != null)
            {
                var p = listView.SelectedItem as Product;

                var lp = new ListProduct
                {
                    ShopListID = sl.ID,
                    ProductID = p.ID
                };

                await App.Database.SaveListProductAsync(lp);

                if (p.ListProducts == null)
                {
                    p.ListProducts = new List<ListProduct>();
                }
                p.ListProducts.Add(lp);

                await Navigation.PopAsync();
            }
        }
    }
}
