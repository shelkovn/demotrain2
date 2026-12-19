using lab9.DB;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace lab9
{
    /// <summary>
    /// Логика взаимодействия для CartWindow.xaml
    /// </summary>
    public partial class CartWindow : Window
    {
        public CartWindow()
        {
            InitializeComponent();
            if (GlobalVars.currentOrder.Count > 0)
            {
                NoItemsWarning.Visibility = Visibility.Collapsed;
                ItemList.ItemsSource = GlobalVars.currentOrder;
            }
        }

        private void ConfirmOrder_Click(object sender, RoutedEventArgs e)
        {
            if (GlobalVars.currentOrder.Count == 0)
            {
                MessageBox.Show("Корзина пуста!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (GlobalVars.currentuser == null)
            {
                MessageBox.Show("Пользователь не авторизован!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            using (ShelkovnDe9Context context = new ShelkovnDe9Context())
            {
                using var transaction = context.Database.BeginTransaction();
                try
                {
                    var now = DateTime.Now;
                    var lastMonthDate = now.AddMonths(-1);

                    Order newOrder = new Order
                    {
                        UserId = GlobalVars.currentuser.Id,
                        Date = DateOnly.FromDateTime(now)
                    };

                    context.Orders.Add(newOrder);
                    context.SaveChanges();

                    foreach (var item in GlobalVars.currentOrder)
                    {
                        var dbShoe = context.Shoes
                            .Include(s => s.Model)
                            .FirstOrDefault(s => s.Id == item.Shoe.Id);

                        if (dbShoe == null)
                        {
                            MessageBox.Show($"Товар «{item.Shoe.Model?.Name}» не найден в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            transaction.Rollback();
                            return;
                        }

                        if (dbShoe.AmountInStock < item.Amount)
                        {
                            MessageBox.Show(
                                $"Недостаточно товара на складе для модели «{dbShoe.Model.Name}» (размер {item.Shoe.Size?.Size}).\nДоступно: {dbShoe.AmountInStock} шт., в заказе: {item.Amount} шт.",
                                "Ошибка оформления заказа",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                            transaction.Rollback();
                            return;
                        }

                        bool orderedLastMonth = context.OrderItems
                            .Where(o => o.Order.UserId == GlobalVars.currentuser.Id
                                     && o.Order.Date.Year == lastMonthDate.Year
                                     && o.Order.Date.Month == lastMonthDate.Month)
                            .Any(o => o.Shoes.ModelId == dbShoe.ModelId);

                        double unitPrice = dbShoe.Model.Price;
                        if (!orderedLastMonth)
                        {
                            unitPrice *= 0.75;
                        }

                        OrderItem orderItem = new OrderItem
                        {
                            OrderId = newOrder.Id,
                            ShoesId = dbShoe.Id,
                            Amount = item.Amount,
                            Price = unitPrice * item.Amount
                        };

                        context.OrderItems.Add(orderItem);
                        dbShoe.AmountInStock -= item.Amount;
                    }

                    context.SaveChanges();
                    transaction.Commit();

                    MessageBox.Show("Заказ успешно оформлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    GlobalVars.currentOrder.Clear();
                    BrowsingWindow window = new BrowsingWindow();
                    window.Show();
                    this.Close();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show($"Ошибка при оформлении заказа:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ClearOrder_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show($"Очистить корзину?", "Подтвердите действие", MessageBoxButton.YesNo, icon: MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                GlobalVars.currentOrder.Clear();
                BrowsingWindow window = new BrowsingWindow();
                window.Show();
                this.Close();
            }
        }

        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {

            BrowsingWindow window = new BrowsingWindow();
            window.Show();
            this.Close();
        }
    }
}
