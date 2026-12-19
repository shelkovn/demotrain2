using lab9.DB;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Automation;

namespace lab9
{
    public class CartItem
    {
        public CartItem(Shoe s, int amount)
        {
            this.Shoe = s;
            this.Amount = amount;
        }
        public Shoe Shoe;
        public int Amount;
    }

    public static class GlobalVars
    {
        public static User? currentuser;



        public static List<CartItem> currentOrder = [];
    }
}
