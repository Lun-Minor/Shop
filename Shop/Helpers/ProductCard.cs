using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Shop.Helpers
{
    /// <summary>
    /// обьект продуктов с отображением цветов, разграничением прав
    /// </summary>
    public class ProductCard
    {


        public ProductCard(Tovar p)
        {
            Id = p.ID;
            Articul = p.Articul;
            Name = p.Name;
            Category = p.Category != null ? p.Category.Name : "";
            Manufacture = p.Manufacture != null ? p.Manufacture.Name : "";
            Supplier = p.Supplier != null ? p.Supplier.Name : "";
            Unit = p.EdinizaIzmerenia;
            Description = p.Description;
            Sale = p.Sale;
            Price = p.Price;
            FinalPrice = Math.Round(p.Price * (100m - p.Sale) / 100m, 2);
            Photo = ImageHelper.Load(p.Photo);

      
            var stocks = p.ProductStock.Where(s => s.Sizes != null).OrderBy(s => s.Sizes.Sizes1).ToList();
            Stock = stocks.Sum(s => s.Stock);
            StockText = stocks.Count == 0 ? "нет"
                : string.Join(", ", stocks.Select(s => SizeHelper.Format(s.Sizes.Sizes1) + " (" + s.Stock + " шт.)"));
            GridText = SizeHelper.Summary(p.Sizes.Select(s => s.Sizes1));


            SearchText = string.Join(" ", new[] { Articul, Name, Category, Manufacture, Supplier, Unit, Description }).ToLowerInvariant();
            if (Stock == 0)
            {
                CardBackground = (Brush)Application.Current.FindResource("OutOfStockBg");
            }
            else if (Sale > 17m)
            {
                CardBackground = (Brush)Application.Current.FindResource("BigDiscountBg");
            }
            else
            {
                CardBackground = (Brush)Application.Current.FindResource("MainBg");
            }
        }

        public int Id { get; private set; }
        public string Articul { get; private set; }
        public string Name { get; private set; }
        public string Category { get; private set; }
        public string Manufacture { get; private set; }
        public string Supplier { get; private set; }
        public string Unit { get; private set; }
        public string Description { get; private set; }
        public int Stock { get; private set; }
        public string StockText { get; private set; }
        public string GridText { get; private set; }
        public decimal Sale { get; private set; }
        public decimal Price { get; private set; }
        public decimal FinalPrice { get; private set; }
        public BitmapImage Photo { get; private set; }
        public Brush CardBackground { get; private set; }
        public string SearchText { get; private set; }

        public string Title { get { return Category + " | " + Name; } }
        public string PriceText { get { return Price.ToString() + " руб."; } }
        public string FinalPriceText { get { return FinalPrice.ToString() + " руб."; } }
        public string SaleText { get { return string.Format("{0:0.##}%", Sale); } }

        public Visibility OldPriceVisibility { get { return Sale > 0 ? Visibility.Visible : Visibility.Collapsed; } }
        public Visibility AdminVisibility { get { return CurrentUser.IsAdmin ? Visibility.Visible : Visibility.Collapsed; } }


    }
}
