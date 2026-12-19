using lab9.DB;
using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для CartItem.xaml
    /// </summary>
    public partial class CartItemCard : UserControl
    {
        public CartItemCard()
        {
            InitializeComponent();
            if (this.DataContext is CartItem i)
            {
                using (ShelkovnDe9Context context = new ShelkovnDe9Context())
                {
                    var now = DateTime.Now;
                    bool orderedlastmonth = context.OrderItems.Where(o => o.Order.UserId == GlobalVars.currentuser.Id && o.Order.Date.Year == now.Year && o.Order.Date.Month == (now.Month - 1)).Any(o => o.Shoes.ModelId == i.Shoe.ModelId);
                    if (!orderedlastmonth)
                    {
                        OldPriceText.Visibility = Visibility.Visible;
                        PriceText.Text = (i.Shoe.Model.Price * 0.75).ToString();
                    }
                }
            }
        }
    }
}
