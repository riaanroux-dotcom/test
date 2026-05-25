using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryManager
{

    public class Product
    {
        public string Name { get; set; } //Properties
        public int Stock { get; set; }

        //Constructor to initialize the product with a name and initial stock
        public Product(string name, int initialStock)
        {
            Name = name;
            Stock = initialStock;
        }

        public bool Sell(int amount)
        {
            if (amount <= Stock)
            {
                Stock -= amount;
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool Restock(int amount)
        {
            if (amount > 0)
            {
                Stock += amount;
                return true;
            } else
            {
                return false;
            }
        }
    }
}
