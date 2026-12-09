using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Data;
using ShopList.Maui.Models;
using ShopList.Maui.Views;
using System.Collections.ObjectModel;

namespace ShopList.Maui.ViewModels
{
    public partial class MainViewModels : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<ShopListItem> _items;
        public MainViewModels()
        {
           // Items = new ObservableCollection<ShopListItem>();
            LoadItems();
        }

        [RelayCommand]
        private async Task ShopItemDetailFormAsync(ShopListItem item)
        {
            await Shell.Current.GoToAsync(nameof(EditShopListItemPage), new Dictionary<string, object> { ["Item"] = item });
        }
        private async Task LoadItems()
        {/*
            Items.Add(new ShopListItem { Nombre = "Leche", Cantidad = 2, Comprado = false });
            Items.Add(new ShopListItem { Nombre = "Pan", Cantidad = 1, Comprado = true });
            Items.Add(new ShopListItem { Nombre = "Harina", Cantidad = 3, Comprado = false });*/
            var allItems = await AppSQLiteDataBase.GetAllAsync();
            Items = new ObservableCollection<ShopListItem>(allItems);
        }
            [RelayCommand]
        private async Task ShowNewShopItemFormAsync()
        {
            await Shell.Current.GoToAsync(nameof(EditShopListItemPage), new Dictionary<string, object>
            {
                { "Item", new ShopListItem() } ,
                {"ParentRefreshAction", RefreshItemsAsync }
            });
        }
        public async Task RefreshItemsAsync(ShopListItem addedItem)
        {
           if (addedItem is not null)
            {
                Items.Add(addedItem);
            }
            else
            {
                var allItems = await AppSQLiteDataBase.GetAllAsync();
                Items = new ObservableCollection<ShopListItem>(allItems);
            }
        }
    }
}