using Shop.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Shop.Pages
{
    public partial class OrderEditPage : Page
    {
        private readonly int? _orderId;

        public OrderEditPage(int? orderId)
        {
            InitializeComponent();

            _orderId = orderId;

            Title = orderId.HasValue ? "Редактирование заказа" : "Добавление заказа";

            HeaderText.Text = Title;

            try
            {
                using (var db = Core.NewContext())
                {
                    var pvzs = db.PVZ.OrderBy(p => p.ID).ToList();
                    var statuses = db.Status.OrderBy(s => s.ID).ToList();

                    PvzBox.ItemsSource = pvzs;
                    StatusBox.ItemsSource = statuses;

                    if (orderId.HasValue)
                    {
                        var order = db.Order.Find(orderId.Value);

                        if (order == null)
                        {
                            MessageBox.Show("Заказ не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        OrderDatePicker.SelectedDate = order.DateOrder;
                        DeliveryDatePicker.SelectedDate = order.DateDelivered;

                        PvzBox.SelectedItem = pvzs.FirstOrDefault(p => p.ID == order.IDPVZ);

                        StatusBox.SelectedItem = statuses.FirstOrDefault(s => s.ID == order.IDSTatus);

                        var articuls = db.OrderProduct.Where(t => t.IDOrder == orderId.Value).Include(t => t.Tovar).Select(t => t.Tovar.Articul).ToList();

                        ArticulBox.Text = string.Join(", ", articuls);
                    }
                    else
                    {
                        OrderDatePicker.SelectedDate = DateTime.Today;

                        if (statuses.Count > 0) StatusBox.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось выполнить операцию:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ArticulBox.Text))
            {
                MessageBox.Show("Укажите артикул товара.");
                return;
            }

            if (!OrderDatePicker.SelectedDate.HasValue || !DeliveryDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Укажите даты заказа и выдачи.");
                return;
            }

            if (DeliveryDatePicker.SelectedDate.Value <
                OrderDatePicker.SelectedDate.Value)
            {
                MessageBox.Show("Дата выдачи не может быть раньше даты заказа.");
                return;
            }

            if (PvzBox.SelectedItem == null || StatusBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус заказа и пункт выдачи.");
                return;
            }

            try
            {
                using (var db = Core.NewContext())
                {
                    var articuls = ArticulBox.Text.Split(new[] { ',', ';', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(a => a.Trim()).Where(a => !string.IsNullOrWhiteSpace(a)).Distinct().ToList();

                    var products = db.Tovar.Where(p => articuls.Contains(p.Articul)).ToList();

                    if (products.Count != articuls.Count)
                    {
                        var found = products.Select(p => p.Articul).ToList();
                        var missing = articuls.Except(found).ToList();

                        MessageBox.Show("Не найдены артикулы: " + string.Join(", ", missing));

                        return;
                    }

                    Order order;

                    if (_orderId.HasValue)
                    {
                        order = db.Order.Find(_orderId.Value);

                        if (order == null)
                        {
                            MessageBox.Show("Заказ не найден.");
                            return;
                        }
                    }
                    else
                    {
                      
                        order = new Order
                        {
                            ID = Core.NextOrderId(db)
                         
                           
                        };

                        db.Order.Add(order);
                    }

                    order.DateOrder = OrderDatePicker.SelectedDate.Value;

                    order.DateDelivered = DeliveryDatePicker.SelectedDate.Value;

                    order.IDPVZ = ((PVZ)PvzBox.SelectedItem).ID;

                    order.IDSTatus = ((Status)StatusBox.SelectedItem).ID;


                   
                    var oldLines = db.OrderProduct.Where(t => t.IDOrder == order.ID).ToList();
                    var productIds = products.Select(p => p.ID).ToList();

                    foreach (var line in oldLines.Where(l => !productIds.Contains(l.IDTovar)))
                    {
                        db.OrderProduct.Remove(line);
                    }

                    var oldProductIds = oldLines.Select(l => l.IDTovar).ToList();
                    foreach (var product in products.Where(p => !oldProductIds.Contains(p.ID)))
                    {
                        db.OrderProduct.Add(new OrderProduct
                        {
                            Order = order,
                            IDTovar = product.ID,
                            count = 1
                        });
                    }

                    db.SaveChanges();
                }

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить заказ:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
