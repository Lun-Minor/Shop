using Shop.Helpers;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Shop.Pages
{

    public partial class ProductEditPage : Page
    {


        private readonly int? _productId;
        private string _photoName = "";
        private string _newPhotoPath;

        
        private List<SizeOption> _gridOptions = new List<SizeOption>();
        private List<SizeOption> _availOptions = new List<SizeOption>();
        
        private ObservableCollection<StockRow> _stockRows = new ObservableCollection<StockRow>();

        public ProductEditPage(int? productId)
        {
            InitializeComponent();
            _productId = productId;

            Title = productId.HasValue ? "Редактирование товара" : "Добавление товара";
            HeaderText.Text = Title;


            IdPanel.Visibility = productId.HasValue ? Visibility.Visible : Visibility.Collapsed;
            PhotoImage.Source = ImageHelper.Placeholder;
            StockControl.ItemsSource = _stockRows;

            try
            {
                using (var db = Core.NewContext())
                {
                    var categories = db.Category.OrderBy(c => c.Name).ToList();
                    var manufactures = db.Manufacture.OrderBy(m => m.Name).ToList();
                    var suppliers = db.Supplier.OrderBy(s => s.Name).ToList();

                    CategoryBox.ItemsSource = categories;
                    ManufactureBox.ItemsSource = manufactures;
                    SupplierBox.ItemsSource = suppliers;

                   
                    _gridOptions = db.Sizes.AsNoTracking().ToList().OrderBy(s => s.Sizes1).Select(s => new SizeOption { Id = s.ID, Value = s.Sizes1 }).ToList();
                    GridBox.ItemsSource = _gridOptions;

                    if (productId.HasValue)
                    {
                        int id = productId.Value;
                        var p = db.Tovar.Include(x => x.Sizes).Include(x => x.ProductStock).FirstOrDefault(x => x.ID == id);
                        if (p == null)
                        {
                            MessageBox.Show("Товар не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }


                        IdBox.Text = p.ID.ToString();
                        ArticulBox.Text = p.Articul;
                        NameBox.Text = p.Name;
                        UnitBox.Text = p.EdinizaIzmerenia;
                        PriceBox.Text = p.Price.ToString("0.##");
                        SaleBox.Text = p.Sale.ToString("0.##");
                        DescriptionBox.Text = p.Description;
                        _photoName = p.Photo ?? "";
                        PhotoImage.Source = ImageHelper.Load(_photoName);

                        CategoryBox.SelectedItem = categories.FirstOrDefault(c => c.ID == p.IDCateogry);
                        ManufactureBox.SelectedItem = manufactures.FirstOrDefault(m => m.ID == p.IDManufacture);
                        SupplierBox.SelectedItem = suppliers.FirstOrDefault(s => s.ID == p.IDSupplier);

                        var gridIds = p.Sizes.Select(s => s.ID).ToList();
                        foreach (var stock in p.ProductStock)
                        {
                            gridIds.Add(stock.IDSizes);
                        }
                        foreach (var option in _gridOptions)
                        {
                            option.IsSelected = gridIds.Contains(option.Id);
                        }

                      foreach (var stock in p.ProductStock)
                        {
                            var option = _gridOptions.FirstOrDefault(o => o.Id == stock.IDSizes);
                            if (option == null) continue;

                            _stockRows.Add(new StockRow
                            {
                                SizeId = option.Id,
                                SizeValue = option.Value,
                                Qty = stock.Stock.ToString()
                            });
                        }
                    }
                    else
                    {

                        SaleBox.Text = "0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить данные:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            RebuildAvailable();
            ResortRows();
            UpdateSizeTexts();
        }

        private static bool TryParseDecimal(string text, out decimal value)
        {
            return decimal.TryParse((text ?? "").Trim().Replace('.', ','), out value);
        }

      
        private void RebuildAvailable()
        {
            var selectedIds = _stockRows.Select(r => r.SizeId).ToList();


            _availOptions = _gridOptions
                .Where(o => o.IsSelected)
                .Select(o => new SizeOption { Id = o.Id, Value = o.Value, IsSelected = selectedIds.Contains(o.Id) })
                .ToList();

            AvailBox.ItemsSource = _availOptions;
        }

       
        private void ResortRows()
        {
            var sorted = _stockRows.OrderBy(r => r.SizeValue).ToList();

            _stockRows.Clear();
            foreach (var row in sorted)
            {
                _stockRows.Add(row);
            }

            NoSizesText.Visibility = _stockRows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

       
        private void UpdateSizeTexts()
        {
            GridBox.Text = SizeHelper.Summary(_gridOptions.Where(o => o.IsSelected).Select(o => o.Value));
            AvailBox.Text = SizeHelper.Summary(_availOptions.Where(o => o.IsSelected).Select(o => o.Value));
        }

        private void GridCheckBox_Click(object sender, RoutedEventArgs e)
        {
            var cb = sender as CheckBox;
            var option = cb != null ? cb.DataContext as SizeOption : null;
            if (option == null) return;

            option.IsSelected = cb.IsChecked == true;


            var gridIds = _gridOptions.Where(o => o.IsSelected).Select(o => o.Id).ToList();
            foreach (var row in _stockRows.Where(r => !gridIds.Contains(r.SizeId)).ToList())
            {
                _stockRows.Remove(row);
            }

            RebuildAvailable();
            ResortRows();
            UpdateSizeTexts();
        }

        private void AvailCheckBox_Click(object sender, RoutedEventArgs e)
        {
            var cb = sender as CheckBox;
            var option = cb != null ? cb.DataContext as SizeOption : null;
            if (option == null) return;

            option.IsSelected = cb.IsChecked == true;

            if (option.IsSelected)
            {
                
                if (!_stockRows.Any(r => r.SizeId == option.Id))
                {
                    _stockRows.Add(new StockRow { SizeId = option.Id, SizeValue = option.Value, Qty = "" });
                }
            }
            else
            {
                var row = _stockRows.FirstOrDefault(r => r.SizeId == option.Id);
                if (row != null) _stockRows.Remove(row);
            }

            ResortRows();
            UpdateSizeTexts();
        }

        private void SizeBox_DropDownClosed(object sender, EventArgs e)
        {
            var box = sender as ComboBox;
            if (box != null) box.SelectedIndex = -1;

            UpdateSizeTexts();
        }



        private void BtnPhoto_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выбор фото товара",
                Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };

            if (dialog.ShowDialog() != true)
                return;

            try
            {

                if (!ImageHelper.FitsLimit(dialog.FileName))
                {
                    MessageBox.Show("Размер изображения больше 300 × 200 пикселей. Выберите изображение поменьше.", "Слишком большое изображение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                PhotoImage.Source = ImageHelper.LoadFile(dialog.FileName);
                _newPhotoPath = dialog.FileName;
            }
            catch
            {
                MessageBox.Show("Не удалось открыть выбранное изображение. Выберите файл в формате JPG или PNG.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

      

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {

            var errors = new List<string>();

            string articul = ArticulBox.Text.Trim();
            string name = NameBox.Text.Trim();
            string unit = UnitBox.Text.Trim();

            if (articul.Length == 0) errors.Add("Укажите артикул.");
            if (name.Length == 0) errors.Add("Укажите наименование товара.");
            if (unit.Length == 0) errors.Add("Укажите единицу измерения.");

            if (!(CategoryBox.SelectedItem is Category)) errors.Add("Выберите категорию.");
            if (!(ManufactureBox.SelectedItem is Manufacture)) errors.Add("Выберите производителя.");
            if (!(SupplierBox.SelectedItem is Supplier)) errors.Add("Выберите поставщика.");

            decimal price;
            if (!TryParseDecimal(PriceBox.Text, out price) || price < 0 || price > 99999999m)
                errors.Add("Цена должна быть числом не меньше 0.");

            decimal sale;
            if (!TryParseDecimal(SaleBox.Text, out sale) || sale < 0 || sale > 100)
                errors.Add("Скидка должна быть числом от 0 до 100.");

        
            var gridIds = _gridOptions.Where(o => o.IsSelected).Select(o => o.Id).ToList();
            if (gridIds.Count == 0)
                errors.Add("Выберите размерную сетку.");

            if (_stockRows.Count == 0)
                errors.Add("Выберите доступные размеры.");

            if (_stockRows.Any(r => !gridIds.Contains(r.SizeId)))
                errors.Add("Доступные размеры должны входить в размерную сетку.");

          
            var quantities = new Dictionary<int, int>();
            var badSizes = new List<string>();
            foreach (var row in _stockRows)
            {
                int qty;
                if (int.TryParse((row.Qty ?? "").Trim(), out qty) && qty >= 0)
                    quantities[row.SizeId] = qty;
                else
                    badSizes.Add(SizeHelper.Format(row.SizeValue));
            }
            if (badSizes.Count > 0)
                errors.Add("Укажите количество (целое число не меньше 0) для размеров: " + string.Join(", ", badSizes) + ".");

            if (errors.Count > 0)
            {
                MessageBox.Show(string.Join("\n", errors), "Проверьте данные", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            price = Math.Round(price, 2);
            sale = Math.Round(sale, 2);


            try
            {
                using (var db = Core.NewContext())
                {
                    int selfId = _productId ?? 0;


                    if (db.Tovar.Any(p => p.Articul == articul && p.ID != selfId))
                    {
                        MessageBox.Show("Товар с таким артикулом уже существует.", "Проверьте данные", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }


                    string photo = _photoName;
                    if (_newPhotoPath != null)
                        photo = ImageHelper.Import(_newPhotoPath);

                    Tovar product;
                    if (_productId.HasValue)
                    {
                        int id = _productId.Value;
                        product = db.Tovar.Include(p => p.Sizes).Include(p => p.ProductStock).FirstOrDefault(p => p.ID == id);
                        if (product == null)
                        {
                            MessageBox.Show("Товар не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }
                    else
                    {
                      
                        product = new Tovar();
                        db.Tovar.Add(product);
                    }


                    product.Articul = articul;
                    product.Name = name;
                    product.EdinizaIzmerenia = unit;
                    product.Price = price;
                    product.Sale = sale;
                    product.Description = DescriptionBox.Text.Trim();
                    product.Photo = string.IsNullOrEmpty(photo) ? null : photo;


                    if (CategoryBox.SelectedItem is Category selectedCategory)
                        product.IDCateogry = selectedCategory.ID;
                    if (ManufactureBox.SelectedItem is Manufacture selectedManufacture)
                        product.IDManufacture = selectedManufacture.ID;
                    if (SupplierBox.SelectedItem is Supplier selectedSupplier)
                        product.IDSupplier = selectedSupplier.ID;


                  
                    var gridSizes = db.Sizes.Where(s => gridIds.Contains(s.ID)).ToList();

                    foreach (var size in product.Sizes.Where(s => !gridIds.Contains(s.ID)).ToList())
                    {
                        product.Sizes.Remove(size);
                    }

                    var gridHave = product.Sizes.Select(s => s.ID).ToList();
                    foreach (var size in gridSizes.Where(s => !gridHave.Contains(s.ID)))
                    {
                        product.Sizes.Add(size);
                    }



                    var stockHave = product.ProductStock.Select(s => s.IDSizes).ToList();

                    foreach (var stock in product.ProductStock.ToList())
                    {
                        int qty;
                        if (quantities.TryGetValue(stock.IDSizes, out qty))
                            stock.Stock = qty;                  
                        else
                            db.ProductStock.Remove(stock);      
                    }

                    foreach (var item in quantities.Where(q => !stockHave.Contains(q.Key)))
                    {
                        db.ProductStock.Add(new ProductStock
                        {
                            Tovar = product,
                            IDSizes = item.Key,
                            Stock = item.Value
                        });
                    }

                    db.SaveChanges();


                    if (_newPhotoPath != null && !string.IsNullOrEmpty(_photoName) && _photoName != photo)
                    {
                        string oldPhoto = _photoName;
                        if (!db.Tovar.Any(p => p.Photo == oldPhoto))
                        {
                            ImageHelper.Delete(oldPhoto);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить товар:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            NavigationService.GoBack();
        }
    }
}
