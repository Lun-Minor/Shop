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

    public partial class OrdersPage : Page
    {
        public OrdersPage()
        {
            InitializeComponent();
            BtnAdd.Visibility = CurrentUser.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            Loaded += (s, e) => LoadData();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var db = Core.NewContext())
                {

                    var orders = db.Order.AsNoTracking().Include(o => o.Status).Include(o => o.PVZ).Include(o => o.User).OrderBy(o => o.ID).ToList();
                    var lines = db.OrderProduct.AsNoTracking().Include(t => t.Tovar).ToList().ToLookup(t => t.IDOrder);
                    var cards = orders.Select(o => new OrderCard(o, lines[o.ID])).ToList();

                    OrdersControl.ItemsSource = cards;
                    EmptyText.Visibility = cards.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
                    CountText.Text = "Заказов: " + cards.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось выполнить операцию:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrderEditPage(null));
        }

        private void Card_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!CurrentUser.IsAdmin) return;

            if (sender is FrameworkElement element && element.DataContext is OrderCard card)
            {
                e.Handled = true;
                int id = card.Id;
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    var page = new OrderEditPage(id);
                    if (NavigationService != null)
                        NavigationService.Navigate(page);
                    else if (Application.Current.MainWindow is MainWindow window)
                        window.MainFrame.Navigate(page);
                }));
            }
        }




        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is FrameworkElement element) || !(element.DataContext is OrderCard card))
                return;

            if (MessageBox.Show("Удалить " + card.Title.ToLowerInvariant() + "?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

            try
            {
                using (var db = Core.NewContext())
                {
                    var order = db.Order.Find(card.Id);
                    if (order != null)
                    {
                      
                        var orderLines = db.OrderProduct.Where(t => t.IDOrder == card.Id).ToList();

                        foreach (var line in orderLines)
                        {
                            db.OrderProduct.Remove(line);
                        }

                        db.Order.Remove(order);
                        db.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось выполнить операцию:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

            }


            LoadData();
        }
    }
}
