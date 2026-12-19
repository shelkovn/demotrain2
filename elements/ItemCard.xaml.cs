using lab9.DB;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace lab9.elements
{
    /// <summary>
    /// Логика взаимодействия для ItemCard.xaml
    /// </summary>
    public partial class ItemCard : UserControl
    {
        public ItemCard()
        {
            InitializeComponent();
        }

        private void UserControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (DataContext is ShoeModel s)
            {
                using (ShelkovnDe9Context context = new ShelkovnDe9Context())
                {
                    int amount = context.Shoes.Where(shoe => shoe.ModelId == s.Id).Sum(shoe => shoe.AmountInStock);
                    AmountLabel.Content = $"{amount} в наличии";
                    if (amount <= 3)
                    {
                        Grid.Background = (SolidColorBrush)new BrushConverter().ConvertFrom("#FF8080")!;
                    }
                    var now = DateTime.Now;
                    bool orderedlastmonth = context.OrderItems.Where(o => o.Order.UserId == GlobalVars.currentuser.Id && o.Order.Date.Year == now.Year && o.Order.Date.Month == (now.Month - 1)).Any(o => o.Shoes.ModelId == s.Id);
                    if (!orderedlastmonth)
                    {
                        OldPriceText.Visibility = Visibility.Visible;
                        PriceText.Text = (s.Price * 0.75).ToString();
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
                        ItemImage.Source = image;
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
                        ItemImage.Source = image;
                    }
                }
            }
        }

        private void Grid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (this.DataContext is ShoeModel s)
            {
                using (ShelkovnDe9Context context = new ShelkovnDe9Context())
                {
                    ShoeModel sm = context.ShoeModels.Include(sh => sh.Shoes).ThenInclude(sh => sh.Size).FirstOrDefault(sh => sh.Id == s.Id);
                    ItemSelectionWindow window = new ItemSelectionWindow(sm);
                    window.Show();
                }
            }
        }
    }
}
