using shoppingListOH.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shoppingListOH.Models
{
    public class Product
    {
        public string Name { get; set; }
        public string Quantifier { get; set; }
        public int Amount { get; set; }
        public bool IsBought { get; set; } = false;
        public bool IsBoughtShopView { get; set; }
        public Color ProductColor { get; set; }
      
        public bool IsOptional { get; set; }
        public string ShopName { get; set; }



        public Product(string name, string quantifier, int amount, bool optional, string shopName)
        {
            Name = name;
            Quantifier = quantifier;
            if (amount < 1)
            {
                Amount = 1;
            }
            else
            {
                Amount = amount;
            }
            IsBought = false;
            IsBoughtShopView = !IsBought;

            IsOptional = optional;
            ShopName = shopName;
        }
        public void Add()
        {
            Amount++;
        }
        public void Substract()
        {
            Amount--;
        }

        
    }
}
