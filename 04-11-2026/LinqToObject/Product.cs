using System;
using System.Collections.Generic;
using System.Text;

namespace LinqToObject
{
    internal class Product
    {
        public Product()
        {
        }

        public Product(int stock, string name, decimal price, string category)
        {
            Stock = stock;
            Name = name;
            Price = price;
            Category = category;
        }



        public int Stock { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }


        public override string ToString()
        {
            return $"{Name} ({Price}) - {Category}, Stok: {Stock}";
        }
    }
}
