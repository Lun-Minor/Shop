using Shop.Helpers;
using System;
using System.Collections.Generic;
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
using System.Data.Entity;

namespace Shop.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page
    {
        private List<SupplierFilter> _supplierFilters = new List<SupplierFilter>();
        private List<ProductCard> _all = new List<ProductCard>();
        private bool _ready; 

        public ProductsPage()
        {
            InitializeComponent();

            FilterPanel.Visibility = CurrentUser.CanFilterProducts ? Visibility.Visible : Visibility.Collapsed;
            BtnAdd.Visibility = CurrentUser.IsAdmin ? Visibility.Visible : Visibility.Collapsed;

            LoadSuppliers();

            _ready = true;


            Loaded += ProductsPage_Loaded;
        }

        private void ProductsPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProducts();
            ApplyFilters();
        }

        private void LoadSuppliers()
        {
            try
            {
                using (var db = Core.NewContext())
                {
                    _supplierFilters.Clear();
                    _supplierFilters.Add(new SupplierFilter { Name = "Все поставщики", IsSelected = true });

                    var suppliers = db.Supplier.AsNoTracking().OrderBy(s => s.Name).Select(s => s.Name).ToList();
                    foreach (var s in suppliers)
                    {
                        _supplierFilters.Add(new SupplierFilter { Name = s, IsSelected = false });
                    }

                    SupplierBox.ItemsSource = _supplierFilters;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось выполнить операцию:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }
        private void SupplierCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox cb && cb.DataContext is SupplierFilter clickedFilter)
            {
                if (clickedFilter.IsSelected)
                {
                    if (clickedFilter.Name == "Все поставщики")
                    {
                        foreach (var f in _supplierFilters.Where(x => x.Name != "Все поставщики"))
                            f.IsSelected = false;
                    }

                    else
                    {
                        var allFilter = _supplierFilters.FirstOrDefault(x => x.Name == "Все поставщики");
                        if (allFilter != null) allFilter.IsSelected = false;
                    }
                }
                else
                {

                    if (!_supplierFilters.Any(x => x.IsSelected))
                    {
                        var allFilter = _supplierFilters.FirstOrDefault(x => x.Name == "Все поставщики");
                        if (allFilter != null) allFilter.IsSelected = true;
                    }
                }


                SupplierBox.Items.Refresh();
                ApplyFilters();
            }
        }

        private void SupplierBox_DropDownClosed(object sender, EventArgs e)
        {
            int selectedCount = _supplierFilters.Count(x => x.IsSelected && x.Name != "Все поставщики");

            if (selectedCount == 0)
                SupplierBox.Text = "Все поставщики";
            else
                SupplierBox.Text = $"Выбрано: {selectedCount}";
        }

        private void LoadProducts()
        {
            try
            {
                using (var db = Core.NewContext())
                {
                   
                    _all = db.Tovar.AsNoTracking().Include(p => p.Category).Include(p => p.Manufacture).Include(p => p.Supplier).Include(p => p.ProductStock).OrderBy(p => p.ID).ToList().Select(p => new ProductCard(p)).ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить продукты:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }

        private void ApplyFilters()
        {
            if (!_ready) return;

            var q = _all;

            if (CurrentUser.CanFilterProducts)
            {
                string text = SearchBox.Text.Trim().ToLowerInvariant();
                if (text.Length > 0)
                {
                    q = q.Where(p => p.SearchText.Contains(text)).ToList();
                }


                var selectedSuppliers = _supplierFilters.Where(x => x.IsSelected && x.Name != "Все поставщики").Select(x => x.Name).ToList();

                if (selectedSuppliers.Count > 0)
                {
                    q = q.Where(p => selectedSuppliers.Contains(p.Supplier)).ToList();
                }

                switch (SortBox.SelectedIndex)
                {
                    case 1:
                        q = q.OrderBy(p => p.Stock).ToList();
                        break;
                    case 2:
                        q = q.OrderByDescending(p => p.Stock).ToList();
                        break;
                   
                }
            }

            ProductsControl.ItemsSource = q;
            EmptyText.Visibility = q.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            CountText.Text = CurrentUser.CanFilterProducts ? "Показано " + q.Count + " из " + _all.Count : "";
        }

        private void Filters_Changed(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            OpenPage(new ProductEditPage(null));
        }

        private void OpenPage(Page page)
        {
            if (NavigationService != null)
            {
                NavigationService.Navigate(page);
                return;
            }

            if (Application.Current.MainWindow is MainWindow window)
                window.MainFrame.Navigate(page);
        }

        private void Card_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!CurrentUser.IsAdmin) return;

            if (sender is FrameworkElement element && element.DataContext is ProductCard card)
            {
                e.Handled = true;
                int id = card.Id;
                Dispatcher.BeginInvoke(new Action(() => OpenPage(new ProductEditPage(id))));
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is FrameworkElement element) || !(element.DataContext is ProductCard card))
                return;

            var answer = MessageBox.Show("Удалить товар «" + card.Name + "»?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answer != MessageBoxResult.Yes) return;

            try
            {
                using (var db = Core.NewContext())
                {

                    if (db.OrderProduct.Any(t => t.IDTovar == card.Id))
                    {
                        MessageBox.Show("Товар нельзя удалить: он присутствует в заказах.", "Удаление невозможно", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }


                    var product = db.Tovar.Include(p => p.Sizes).Include(p => p.ProductStock).FirstOrDefault(p => p.ID == card.Id);
                    if (product != null)
                    {                      
                        foreach (var stock in product.ProductStock.ToList())
                        {
                            db.ProductStock.Remove(stock);
                        }
                        product.Sizes.Clear();

                        db.Tovar.Remove(product);
                        db.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось выполнить операцию:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            LoadProducts();
            ApplyFilters();

        }
    }
}
