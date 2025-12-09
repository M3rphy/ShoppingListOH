using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using shoppingListOH.Models;
using shoppingListOH.ViewModels;
using System.Diagnostics;



namespace shoppingListOH.ViewModels
{
    public partial class ProductViewModel : ObservableObject
    {
        
        public Product _product;
        public CategoryViewModel _parent;

        public string Name
        {
            get =>_product.Name;
            set
            {
                if (_product.Name != value)
                {
                    _product.Name = value;
                    OnPropertyChanged();
                }
            }
        }
        public string Quantifier
        {
            get => _product.Quantifier;
            set
            {
                if (_product.Quantifier != value)
                {
                    _product.Quantifier = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsBought
        {
            get => _product.IsBought;
            set
            {
                if (_product.IsBought != value)
                {
                    _product.IsBought = value;
                    OnPropertyChanged();
                }
            }
        }
        public bool IsBoughtShopView
        {
            get => !_product.IsBought;
            set
            {
                if (_product.IsBoughtShopView != value)
                {
                    _product.IsBoughtShopView = value;
                    OnPropertyChanged();
                }
            }
        }
        public bool IsOptional
        {
            get => _product.IsOptional;
            set
            {
                if (_product.IsOptional != value)
                {
                    _product.IsOptional = value;
                    OnPropertyChanged();
                }
            }
        }
        public string IsOptionalText
        {
            get => IsOptional ? "(opcjonalny)" : "";
        }
        public int Amount
        {
            get => _product.Amount;
            set
            {
                _product.Amount = value;
                OnPropertyChanged();
            }
        }
        public Color ProductColor
        {
            get => _product.ProductColor;
            set
            {
                _product.ProductColor = value;
                OnPropertyChanged();
            }
        }
        public string ProductName
        {
            get => _product.Name;
            set
            {
                _product.Name = value;
                OnPropertyChanged();
            }
        }
        public string ShopName
        {
            get => _product.ShopName;
            set
            {
                _product.ShopName = value;
                OnPropertyChanged();
            }
        }
        public ListViewModel _list { get; set; }

        public IRelayCommand IncreaseQuantityCommand { get; set; }
        public IRelayCommand DecreaseQuantityCommand { get; set; }
        public IRelayCommand DeleteProductCommand { get; set; }

        public ProductViewModel(string name, string unit, int amount, bool optional, string shopName, CategoryViewModel parent, ListViewModel list)
        {
            //Trace.WriteLine("ProductViewModel constructor called");
            _list = list;
            _parent = parent;
            _list.LoadAllProducts();
            _product = new Product(name, unit, amount, optional,shopName)
            {
                ProductColor = Colors.White
            };
            IncreaseQuantityCommand = new RelayCommand(() =>
            {
                Amount++;
                OnPropertyChanged(nameof(Amount));
                _list.Save();
            });
            DecreaseQuantityCommand = new RelayCommand(() =>
            {
                if (Amount > 1)
                    Amount--;
                OnPropertyChanged(nameof(Amount));
                _list.Save();
            });
            DeleteProductCommand = new RelayCommand(Delete);
            
            
        }
        public  void Delete()
        {
            _parent.Products.Remove(this);
            _parent.IsVisible = _parent.Products.Count > 0;
            OnPropertyChanged(nameof(_parent.IsVisible));
            _list.LoadAllProducts();
            _list.Save();
        }
        [RelayCommand]
        async Task SelectDateAsync()
        {
            //_list.RefreshShopListView();
            _parent.SortProducts();
            IsBoughtShopView = !IsBought;
            Trace.WriteLine("SelectDateAsync called");
            if (IsBought)
            {
                
                ProductColor = Colors.DarkGray;
                OnPropertyChanged(nameof(ProductColor));
                Trace.WriteLine("Color changed to LightGray");
            }
            else
            {
                ProductColor = Colors.White;
                OnPropertyChanged(nameof(ProductColor));
                Trace.WriteLine("Color changed to Black");
            }
            await _list.Save();
        }
    }
}
