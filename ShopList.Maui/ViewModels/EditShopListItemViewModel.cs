using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Data;
using ShopList.Maui.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopList.Maui.ViewModels
{
    public partial class EditShopListItemViewModel : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private ShopListItem _item;
        protected Func<ShopListItem, Task> ParentRefreshAction { get; set; }
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Item", out var item))
            {
                Item = (ShopListItem)item;
            }
            if (query.TryGetValue("ParentRefreshAction", out var refreshAction))
            {
                ParentRefreshAction = (Func<ShopListItem, Task>)refreshAction;
            }
        }
        [RelayCommand]
        public async Task SaveAsync()
        {
            await AppSQLiteDataBase.AddAsync(Item);
            await ParentRefreshAction(Item);
            //Regresar a la pantalla principal
            await Shell.Current.GoToAsync("..");
        }
    }
}
