using lab9.DB;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для BrowsingWindow.xaml
    /// </summary>
    public partial class BrowsingWindow : Window
    {
        public ObservableCollection<ShoeModel> ShoeModels = [];
        private CollectionViewSource _shoesource;
        public BrowsingWindow()
        {
            InitializeComponent();
            RefreshList();

        }

        public void RefreshList()
        {
            try
            {
                ShoeModels.Clear();
                using (var context = new ShelkovnDe9Context())
                {
                    var models = context.ShoeModels.Include(s => s.Category).Include(s => s.Manufacturer);
                    foreach (var i in models)
                    {
                        ShoeModels.Add(i);
                    }
                    if (ItemList.ItemsSource == null)
                    {
                        _shoesource = new() { Source = ShoeModels };
                        ItemList.ItemsSource = _shoesource.View;
                        _shoesource.Filter += ShoeFilter;
                    }
                    else
                    {
                        _shoesource.View.Refresh();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ShoeFilter(object sender, FilterEventArgs e)
        {
            e.Accepted = true;
        }
    }
}
