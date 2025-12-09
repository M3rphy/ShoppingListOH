using shoppingListOH.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shoppingListOH.Models
{
    public class Category
    {
        public string Name { get; set; }
        public bool IsVisible { get; set; } = false;
        public bool IsExtended { get; set; } = false;
        public string ExtendedText { get; set; } = "▼";

        public ObservableCollection<ProductViewModel> Products { get; set; }
        public Category()
        {
            Products = new ObservableCollection<ProductViewModel>();
        }
        public Category(string name)
        {
            Name = name;
            Products = new ObservableCollection<ProductViewModel>();
        }
        public void AddProduct(ProductViewModel product)
        {
            Products.Add(product);
        }
        public void SortProducts()
        {
            var sortedProducts = new ObservableCollection<ProductViewModel>(
                Products.OrderBy(p => p.IsBought)
            );
            Products = sortedProducts;
        }
    }
}
