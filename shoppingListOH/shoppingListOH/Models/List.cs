using shoppingListOH.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.IO;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;

namespace shoppingListOH.Models
{
    public class List
    {
        public ObservableCollection<CategoryViewModel> Categories { get; set; } = new();
        public ObservableCollection<string> ShopsList { get; set; } = new();
        private string path = Path.Combine(FileSystem.AppDataDirectory, "List.xml");
        public List()
        {

        }

        public async Task Save()
        {
            try
            {
                Trace.WriteLine("Saving list to XML...");

                var directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                var root = new XElement("shoppinglist",
                    new XElement("shopslist",
                        from shopItem in ShopsList
                        select new XElement("item", shopItem)
                    ),
                    new XElement("categories",
                        from category in Categories
                        select new XElement("category",
                            new XAttribute("name", category.Name),
                            from product in category.Products
                            select new XElement("product",
                                new XAttribute("name", product.Name),
                                new XAttribute("Quantifier", product.Quantifier),
                                new XAttribute("amount", product.Amount),
                                new XAttribute("isBought", product.IsBought),
                                new XAttribute("isBoughtShopView", product.IsBoughtShopView),
                                new XAttribute("optional", product.IsOptional),
                                new XAttribute("shopName", product.ShopName),
                                new XAttribute("color", product.ProductColor.ToHex())
                            )
                        )
                    )
                );

                await File.WriteAllTextAsync(path, new XDocument(root).ToString());

                Trace.WriteLine($"Saved file to: {path}");
                Trace.WriteLine($"File exists after write: {File.Exists(path)}");
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error saving list: {ex}");
                try
                {
                    // Pokaż alert na UI, przydatne podczas debugowania
                    MainThread.BeginInvokeOnMainThread(async () =>
                    {
                        if (Application.Current?.MainPage != null)
                            await Application.Current.MainPage.DisplayAlert("Save error", ex.Message, "OK");
                    });
                }
                catch { /* nie blokuj dalszego rzucania */ }

                // Rzuć dalej, aby testy/tryb debug pokazały problem — usuń rzut po zdiagnozowaniu
                throw;
            }
        }

        public async Task Load(ListViewModel list)
        {
            try
            {
                Trace.WriteLine("Loading list from XML...");
                if (!File.Exists(path))
                {
                    return;
                }

                XDocument doc = XDocument.Load(path);

                var shopslistElement = doc.Element("shopslist")
                                      ?? doc.Root?.Element("shopslist")
                                      ?? (doc.Root?.Name == "shopslist" ? doc.Root : null);

                if (shopslistElement != null)
                {
                    ShopsList.Clear();
                    foreach (var itemElem in shopslistElement.Elements("item"))
                    {
                        var shopName = itemElem?.Value;
                        if (!string.IsNullOrWhiteSpace(shopName))
                            ShopsList.Add(shopName);
                    }
                }

                IEnumerable<XElement> categoryElements = Enumerable.Empty<XElement>();
                var categoriesContainer = doc.Element("categories") ?? doc.Root?.Element("categories");
                if (categoriesContainer != null)
                {
                    categoryElements = categoriesContainer.Elements("category");
                }
                else if (doc.Root != null)
                {
                    categoryElements = doc.Root.Elements("category");
                }

                Categories.Clear();
                foreach (var catElem in categoryElements)
                {
                    string catName = catElem.Attribute("name")?.Value ?? string.Empty;
                    CategoryViewModel category = new CategoryViewModel(catName);
                    var productElements = catElem.Elements("product");
                    foreach (var prodElem in productElements)
                    {
                        string prodName = prodElem.Attribute("name")?.Value ?? string.Empty;
                        string quantifier = prodElem.Attribute("Quantifier")?.Value ?? "szt.";
                        int amount = int.TryParse(prodElem.Attribute("amount")?.Value, out var a) ? a : 1;
                        bool isBought = bool.TryParse(prodElem.Attribute("isBought")?.Value, out var b) && b;
                        bool isBoughtShopView = bool.TryParse(prodElem.Attribute("isBoughtShopView")?.Value, out var sb) && sb;
                        bool optional = bool.TryParse(prodElem.Attribute("optional")?.Value, out var o) && o;
                        string shopName = prodElem.Attribute("shopName")?.Value ?? string.Empty;
                        string colorHex = prodElem.Attribute("color")?.Value ?? "#FFFFFFFF";
                        ProductViewModel product = new ProductViewModel(prodName, quantifier, amount, optional,shopName, category, list)
                        {
                            IsBought = isBought,
                            ProductColor = Color.FromHex(colorHex)
                        };
                        category.Products.Add(product);
                    }
                    Categories.Add(category);
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error loading list: {ex}");
            }
        }
    }
}

