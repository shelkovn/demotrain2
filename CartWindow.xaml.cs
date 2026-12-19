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
            BrowsingWindow window = new BrowsingWindow();
            window.Show();
            this.Close();
        }

        private void ClearOrder_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show($"Очистить корзину?", "Подтвердите действие", MessageBoxButton.YesNo, icon: MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                GlobalVars.currentOrder.Clear();
                ItemList.Items.Clear();
                NoItemsWarning.Visibility = Visibility.Visible;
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
