using lab9.DB;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
            FillCategories();
            if (GlobalVars.currentuser != null)
            {
                NameLabel.Content = GlobalVars.currentuser.FullName;
            }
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


        private void FillCategories()
        {
            using (ShelkovnDe9Context context = new ShelkovnDe9Context())
            {
                var categories = context.Categories.ToList();
                categories.Insert(0, new Category { Id = 0, Name = "Все категории" });
                FilterBox.ItemsSource = categories;
            }
        }

        private void ShoeFilter(object sender, FilterEventArgs e)
        {
            bool accepted = true;
            string query = SearchBox.Text;
            int categoryfilter = (int?)FilterBox.SelectedValue ?? 0 ;
            if (e.Item is ShoeModel s)
            {
                if (!string.IsNullOrEmpty(query))
                {
                    bool nameHit = s.Name.Contains(query, StringComparison.OrdinalIgnoreCase);
                    bool descHit = s.Description.Contains(query, StringComparison.OrdinalIgnoreCase);
                    accepted = nameHit || descHit;
                }
                if (categoryfilter > 0) // -1 - none selected, 0 - all categories, do not filter
                {
                    bool categoryHit = s.CategoryId == categoryfilter;
                    accepted = categoryHit && accepted;
                }
            }
            e.Accepted = accepted;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_shoesource != null)
            {
                RefreshList();
            }

        }

        private void FilterBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_shoesource != null)
            {
                RefreshList();
            }
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _shoesource.SortDescriptions.Clear();
            if (SortBox.SelectedIndex != -1)
            {
                _shoesource.SortDescriptions.Add(new SortDescription("Price", SortBox.SelectedIndex == 0 ? ListSortDirection.Ascending : ListSortDirection.Descending));
            }
            _shoesource.View.Refresh();
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            CartWindow window = new CartWindow();
            window.Show();
            this.Close();
        }
    }
}
