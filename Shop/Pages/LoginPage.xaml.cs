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

namespace Shop.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
            Loaded += (s, e) => LoginBox.Focus();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;

            if (login.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Введите логин и пароль.", "Авторизация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = Core.NewContext())
                {
                    var user = db.User.ToList().FirstOrDefault(u =>
                        string.Equals((u.login ?? "").Trim(), login, StringComparison.OrdinalIgnoreCase));

                    if (user == null || !string.Equals((user.Password ?? "").Trim(), password, StringComparison.Ordinal))
                    {
                        MessageBox.Show("Неверный логин или пароль.", "Авторизация",
                            MessageBoxButton.OK, MessageBoxImage.Error);

                        PasswordBox.Clear();
                        return;
                    }

                    string roleName = db.Role.Where(r => r.ID == user.IDRole).Select(r => r.Role1).FirstOrDefault();
                    CurrentUser.Set(user, roleName);
                }

            }

            catch (Exception ex)
            {
                MessageBox.Show("Не удалось выполнить операцию:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                
                return;
            }

            NavigationService?.Navigate(new ProductsPage());
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.SetGuest();
            NavigationService?.Navigate(new ProductsPage());
        }
    }
}