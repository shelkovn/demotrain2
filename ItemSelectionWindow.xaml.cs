using lab9.DB;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace lab9
{
    /// <summary>
    /// Логика взаимодействия для ItemSelectionWindow.xaml
    /// </summary>
    public partial class ItemSelectionWindow : Window
    {
        public ItemSelectionWindow(ShoeModel s)
        {
            InitializeComponent();
            this.DataContext = s;

            FillSizes();

            using (ShelkovnDe9Context context = new ShelkovnDe9Context())
            {
                var now = DateTime.Now;
                bool orderedlastmonth = context.OrderItems.Where(o => o.Order.UserId == GlobalVars.currentuser.Id && o.Order.Date.Year == now.Year && o.Order.Date.Month == (now.Month - 1)).Any(o => o.Shoes.ModelId == s.Id);
                if (!orderedlastmonth)
                {
                    OldPriceBox.Visibility = Visibility.Visible;
                    NewPriceBox.Text = (s.Price * 0.75).ToString();
                }
            }
            if (!string.IsNullOrEmpty(s.ImagePath))
            {
                try
                {
                    string basedir = AppDomain.CurrentDomain.BaseDirectory;
                    string targetdir;
                    if (basedir.Contains(@"\bin\"))
                    {
                        DirectoryInfo projectdir = Directory.GetParent(basedir).Parent.Parent.Parent;
                        targetdir = System.IO.Path.Combine(projectdir.FullName, "Pictures", s.ImagePath);
                    }
                    else
                    {
                        targetdir = System.IO.Path.Combine(basedir, "Pictures", s.ImagePath);
                    }
                    BitmapImage image = new BitmapImage();
                    using (var stream = new FileStream(targetdir, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        image.BeginInit();
                        image.CacheOption = BitmapCacheOption.OnLoad;
                        image.StreamSource = stream;
                        image.EndInit();
                    }
                    image.Freeze();
                    ItemImg.Source = image;
                }
                catch
                {
                    string basedir = AppDomain.CurrentDomain.BaseDirectory;
                    string targetdir;
                    if (basedir.Contains(@"\bin\"))
                    {
                        DirectoryInfo projectdir = Directory.GetParent(basedir).Parent.Parent.Parent;
                        targetdir = System.IO.Path.Combine(projectdir.FullName, "Pictures", "picture.png");
                    }
                    else
                    {
                        targetdir = System.IO.Path.Combine(basedir, "Pictures", "picture.png");
                    }
                    BitmapImage image = new BitmapImage();
                    using (var stream = new FileStream(targetdir, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        image.BeginInit();
                        image.CacheOption = BitmapCacheOption.OnLoad;
                        image.StreamSource = stream;
                        image.EndInit();
                    }
                    image.Freeze();
                    ItemImg.Source = image;
                }
            }
        }

        void FillSizes()
        {
            if (this.DataContext is ShoeModel sm)
            {
                using (ShelkovnDe9Context context = new ShelkovnDe9Context())
                {
                    var sizes = context.Shoes.Where(s => s.ModelId == sm.Id && s.AmountInStock > 0).Select(s => s.Size).ToList();
                    if (sizes.Any())
                    {
                        SizesBox.Items.Clear();
                        SizesBox.ItemsSource = sizes;
                    }
                }
            }
        }

        private void SizesBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.DataContext is ShoeModel sm && SizesBox.SelectedItem!= null)
            {
                ShoeSize size = (ShoeSize)SizesBox.SelectedItem;
                using (ShelkovnDe9Context context = new ShelkovnDe9Context())
                {
                    var shoe = context.Shoes.FirstOrDefault(s => s.ModelId == sm.Id && s.SizeId == size.Id);
                    if (shoe != null) 
                    {
                        AmountBox.Text = $"{shoe.AmountInStock.ToString()} шт. в наличии";
                    }
                }
            }
        }

        private void OrderAmountBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            //OrderAmountBox.Text = OrderAmountBox.Text;
        }

        private void AddToOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is ShoeModel sm)
            {
                if (SizesBox.SelectedItem == null)
                {
                    MessageBox.Show("Выберите размер");
                    return;
                }
                ShoeSize size = (ShoeSize)SizesBox.SelectedItem;
                int amount;
                if (!Int32.TryParse(OrderAmountBox.Text, out amount))
                {
                    MessageBox.Show("Введите валидное количество для заказа");
                    return;
                }
                if (amount <= 0)
                {
                    MessageBox.Show("Введите положительное количество для заказа");
                    return;
                }
                using (ShelkovnDe9Context context = new ShelkovnDe9Context())
                {
                    var shoe = context.Shoes.FirstOrDefault(s => s.ModelId == sm.Id && s.SizeId == size.Id);
                    if (shoe != null)
                    {
                        if (shoe.AmountInStock < amount)
                        {
                            MessageBox.Show("Количество в заказе превышает количество на складе");
                            return;
                        }
                        GlobalVars.currentOrder.Add(new CartItem(shoe, amount));
                    }
                }
            }
        }

    }
}
