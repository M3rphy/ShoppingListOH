using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using shoppingListOH.Models;
using System.Diagnostics;
using shoppingListOH.Views;

namespace shoppingListOH.ViewModels
{
    public partial class ListViewModel : ObservableObject
    {
        static public List _list = new();
      
        public ObservableCollection<CategoryViewModel> Categories { get; set; } = new();

        public CategoryViewModel SelectedCategory 
        { 
            get => _selectedCategory; 
            set
            {
                if(_selectedCategory != value) {
                    _selectedCategory = value;
                    OnPropertyChanged();
                }
            }
        }
        public CategoryViewModel _selectedCategory;
        public string SelectedQuantifier 
        { 
            get => _selectedQuantifier;
            set
            {
                if (_selectedQuantifier != value) {
                    _selectedQuantifier = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _selectedQuantifier;
        public string ProductName { get; set; } = "";
        public ObservableCollection<string> ShopsList { get; set; } = new();
        public string SelectedShop
        {
            get => _selectedShop;
            set 
            {
                if(_selectedShop != value)
                {
                    _selectedShop = value;
                    OnPropertyChanged();
                }
            }
        } 
        private string _selectedShop;
        public string NewShopName { get; set; } = "";
        public int ProductAmount { get; set; } = 1;
        public bool IsOptional { get; set; } 

        public ObservableCollection<string> QuantifiersList { get; set; } = new()
        {
            "szt.",
            "kg",
            "g",
            "l",
            "ml",
            "opak.",
            "paczka"
        };
        public IRelayCommand AddProductCommand { get; }
        public IRelayCommand AddAmountCommand { get; }
        public IRelayCommand SubAmountCommand { get; }
        public IRelayCommand AddCategoryCommand { get; }
        public IRelayCommand SortByNameCommand { get; }
        public IRelayCommand SortByAmountCommand { get; }
        public IRelayCommand SortByShopCommand { get; }
        public IRelayCommand GoToViewCommand { get; }
        public IRelayCommand GoToFormCommand { get; }

        public ListViewModel()
        {
            SelectedQuantifier = QuantifiersList.FirstOrDefault();

            Categories = _list.Categories ?? new ObservableCollection<CategoryViewModel>();
            SelectedCategory = Categories.FirstOrDefault();
            SortByNameCommand = new RelayCommand(SortByName);
            SortByAmountCommand = new RelayCommand(SortByAmount);
            SortByShopCommand = new RelayCommand(SortByShop);
            AddProductCommand = new RelayCommand(AddProduct);
            GoToFormCommand = new RelayCommand(async () =>
            {
                await Application.Current.MainPage.Navigation.PushAsync(new ListPage());
            });
            GoToViewCommand = new RelayCommand(async () =>
            {
                await Application.Current.MainPage.Navigation.PushAsync(new ListShopView());
            });
            AddAmountCommand = new RelayCommand(() => {
                ProductAmount++;
                Trace.WriteLine(ProductAmount);
                OnPropertyChanged(nameof(ProductAmount));
            });
            SubAmountCommand = new RelayCommand(() => 
            { 
                if(ProductAmount > 1)
                    ProductAmount--; 
                Trace.WriteLine(ProductAmount); 
                OnPropertyChanged(nameof(ProductAmount)); 
            });  
            AddCategoryCommand = new RelayCommand(async () =>
            {
                string input = await Application.Current.MainPage.DisplayPromptAsync("Nawa Kategoria", "Podaj Nazwe Kategori");
                Categories.Add(new CategoryViewModel(input));
                OnPropertyChanged(nameof(Categories));
                await _list.Save();
            });
            LoadAllProducts();


            _ = LoadAsync();
        }
     
        public ObservableCollection<ProductViewModel> AllProducts { get; set; } = new ();

        public void LoadAllProducts()
        {

            Trace.WriteLine("Loading all products");
            AllProducts.Clear();
            foreach (var category in Categories)
            {
                foreach (var product in category.Products)
                {
                    AllProducts.Add(product);
                }
            }
            OnPropertyChanged(nameof(AllProducts));
        }


        public async Task LoadAsync()
        {
            try
            {
                await _list.Load(this);
                if (_list.Categories != null)
                {
                    ShopsList = _list.ShopsList;
                    Categories = _list.Categories;
                    OnPropertyChanged(nameof(Categories));
                    LoadAllProducts();
                    SelectedCategory = Categories.FirstOrDefault();
                    SelectedShop = ShopsList.FirstOrDefault();
                    OnPropertyChanged(nameof(SelectedCategory));
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex);
            }
        }
        public async Task Save()
        {
            await _list.Save();  
        }

        async public void AddProduct()
        {
            
            if (ProductName == "")
            {
                await App.Current.MainPage.DisplayAlert("Error","Podaj nazwe produktu","OK");
                return;
            }
            //Trace.WriteLine(_selectedShop);

            _selectedCategory.AddProduct(ProductName, _selectedQuantifier, ProductAmount,IsOptional,NewShopName, this);
            OnPropertyChanged(nameof(Categories));
            OnPropertyChanged(nameof(AllProducts));
            AddShops();
            LoadAllProducts();
            await _list.Save();
   
        }
        async public void AddShops()
        {
            if(!_list.ShopsList.Contains(NewShopName)|| NewShopName=="")
            {
                _list.ShopsList.Add(NewShopName);
            }
            return;
        }
        public void SortByName()
        {
            LoadAllProducts();
            if (AllProducts == null || AllProducts.Count == 0)
                return;

            var sorted = AllProducts
                .OrderBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            AllProducts.Clear();
            foreach (var product in sorted)
                AllProducts.Add(product);

            OnPropertyChanged(nameof(AllProducts));
        }
        public void SortByAmount()
        {
            LoadAllProducts(); 
            if (AllProducts == null || AllProducts.Count == 0)
                return;

            var sorted = AllProducts
                .OrderByDescending(p => p.Amount)
                .ToList();

            AllProducts.Clear();
            foreach (var product in sorted)
                AllProducts.Add(product);

            OnPropertyChanged(nameof(AllProducts));
        }
        public void SortByShop()
        {

            LoadAllProducts();

            foreach (var shop in AllProducts)
            {
                Trace.WriteLine(shop.ShopName+" lista");
            }



                Trace.WriteLine(_selectedShop+"aa");
            var filtered = AllProducts
        .Where(p =>
            !string.IsNullOrWhiteSpace(p.ShopName) &&
            !string.IsNullOrWhiteSpace(_selectedShop) &&
            p.ShopName.Trim().Equals(_selectedShop.Trim(), StringComparison.OrdinalIgnoreCase)
        )
        .ToList();

            AllProducts.Clear();
            foreach (var product in filtered)
                AllProducts.Add(product);

            OnPropertyChanged(nameof(AllProducts));
        }
    }
}
