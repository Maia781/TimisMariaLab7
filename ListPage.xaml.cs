using TimisMariaLab7.Models;
namespace TimisMariaLab7;

public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent();
	}

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        Shop selectedShop = (ShopPicker.SelectedItem as Shop);
        slist.ShopID = selectedShop.ID;
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((ShopList)
       this.BindingContext)
        {
            BindingContext = new Product()
        });

    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var items = await App.Database.GetShopsAsync();
        ShopPicker.ItemsSource = (System.Collections.IList)items;
        ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");

        var shopl = (ShopList)BindingContext;

        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }

    async void OnDeleteItemClicked(object sender, EventArgs e)
    {
        var shopl = (ShopList)BindingContext;

        
        var selectedProduct = listView.SelectedItem as Product;
        if (selectedProduct == null)
        {
            await DisplayAlert("Eroare", "Selecteaz? un produs din list?.", "OK");
            return;
        }

        
        var listProducts = await App.Database.GetListProductsRawAsync(shopl.ID);
        var linkToDelete = listProducts.FirstOrDefault(lp => lp.ProductID == selectedProduct.ID);

        if (linkToDelete != null)
        {
            await App.Database.DeleteListProductAsync(linkToDelete);
            listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
        }
    }

}