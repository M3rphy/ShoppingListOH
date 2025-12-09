using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using shoppingListOH.Models;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;

namespace shoppingListOH.ViewModels
{
    public class CategoryViewModel : ObservableObject
    {
        public Category _category;
        public bool IsExtended
        {
            get => _category.IsExtended;
            set
            {
                if (_category.IsExtended != value)
                {
                    _category.IsExtended = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(ExtendedText));
                }
            }
        }
        public string ExtendedText
        {
            get => IsExtended ? "▼" : "►";
            set
            {
                OnPropertyChanged();
            }
        }
        public bool IsVisible
        {
            get => Products.Count > 0 ? true : false;
            set
            {
                OnPropertyChanged();
            }
        }

        public IRelayCommand IsExtendedCommand { get; set; }

        public CategoryViewModel(string name)
        {
            _category = new Category(name);

            
            IsExtendedCommand = new RelayCommand(() =>
            {
                IsExtended = !IsExtended;
                Trace.WriteLine($"IsExtended toggled: {IsExtended}");
            });
        }
        public void SortProducts()
        {
            
            var sortedProducts = new ObservableCollection<ProductViewModel>(
                Products.OrderBy(p => p.IsBought)
            );
            Products = sortedProducts;
        }
        public string Name
        {
            get => _category.Name;
            set
            {
                if (_category.Name != value)
                {
                    _category.Name = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<ProductViewModel> Products
        {
            get => _category.Products;
            set
            {
                if (_category.Products != value)
                {
                    _category.Products = value;
                    OnPropertyChanged();
                }
            }
        }

        public void AddProduct(string name, string quantifier, int amount,bool optional,string shopName, ListViewModel list)
        {
            _category.AddProduct(new ProductViewModel(name, quantifier, amount,optional,shopName, this, list));
            OnPropertyChanged(nameof(Products));
            OnPropertyChanged(nameof(IsVisible));
        }
    }
}
