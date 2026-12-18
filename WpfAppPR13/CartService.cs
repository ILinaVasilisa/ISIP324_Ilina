using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppPR13
{
    public static class CartService
    {
        public static Dictionary<Products, int> Items = new Dictionary<Products, int>();

        public static void AddItem(Products product, int quantity)
        {
            if (Items.ContainsKey(product))
                Items[product] += quantity;
            else
                Items[product] = quantity;
        }

        public static void RemoveItem(Products product) => Items.Remove(product);
        public static void Clear() => Items.Clear();
    }
}