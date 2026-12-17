using Shop.Helpers;
using Shop.Pages;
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

namespace Shop
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {

            InitializeComponent();

            MainFrame.Navigated += MainFrame_Navigated;
            MainFrame.Navigate(new LoginPage());

        }
        private Type CurrentPageType =>
    (MainFrame.Content as Page)?.GetType();

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (e.Content is Page page)
            {
                Title = page.Title;


                if (page is ProductsPage)
                {
                    BtnBack.Visibility = Visibility.Collapsed;
                }
                else
                {
                    BtnBack.Visibility = (MainFrame.CanGoBack && !CurrentUser.IsGuest) ? Visibility.Visible : Visibility.Collapsed;
                }
            }

            UpdateHeader();
        }
        private void UpdateHeader()
        {
            bool loggedIn = CurrentUser.FullName != null;

            if (loggedIn)
            {
                TxtUser.Text = CurrentUser.FullName +
                    (CurrentUser.IsGuest ? "" : " (" + CurrentUser.RoleName + ")");

                BtnLogout.Content = CurrentUser.IsGuest ? "Ко входу" : "Выйти";
                BtnLogout.Visibility = Visibility.Visible;

                if (CurrentUser.IsGuest)
                {
                    BtnProducts.Visibility = Visibility.Collapsed;
                    BtnOrders.Visibility = Visibility.Collapsed;
                }
                else
                {
                    // Скрываем кнопку товаров, если уже на странице товаров
                    BtnProducts.Visibility =
                        CurrentUser.CanFilterProducts &&
                        CurrentPageType != typeof(ProductsPage)
                        ? Visibility.Visible
                        : Visibility.Collapsed;

                    // Скрываем кнопку заказов, если уже на странице заказов
                    BtnOrders.Visibility =
                        CurrentUser.CanViewOrders &&
                        CurrentPageType != typeof(OrdersPage)
                        ? Visibility.Visible
                        : Visibility.Collapsed;
                }
            }
            else
            {
                TxtUser.Text = "";
                BtnLogout.Visibility = Visibility.Collapsed;
                BtnProducts.Visibility = Visibility.Collapsed;
                BtnOrders.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }

        private void BtnProducts_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProductsPage());
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new OrdersPage());
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.Clear();
            MainFrame.Navigate(new LoginPage());
            while (MainFrame.CanGoBack)
            {
                MainFrame.RemoveBackEntry();
            }
        }
    }
}