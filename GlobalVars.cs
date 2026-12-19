using lab9.DB;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Automation;
using Microsoft.EntityFrameworkCore;

namespace lab9
{
    public class CartItem
    {
        public Shoe Shoe { get; set; }
        public int Amount { get; set; }
        public CartItem(Shoe s, int amount)
        {
           Amount = amount;

           using (ShelkovnDe9Context context = new ShelkovnDe9Context())
           {
                Shoe = context.Shoes.Include(sh => sh.Model).Include(sh => sh.Size).FirstOrDefault(shoe => shoe.Id == s.Id);
           }
        }
    }

    public static class GlobalVars
    {
        public static User? currentuser;



        public static List<CartItem> currentOrder = [];
    }
}
