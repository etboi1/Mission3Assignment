using System;
using System.Collections.Generic;
using System.Text;

namespace Mission3Assignment
{
    internal class FoodItem
    {
        private readonly string name;
        private readonly string category;
        private readonly int quantity;
        private readonly DateOnly expirationDate;

        public FoodItem(string name, string category, int quantity, DateOnly expirationDate)
        {
            this.name = name;
            this.category = category;
            this.quantity = quantity;
            this.expirationDate = expirationDate;
        }

        public string getName()
        {
            return this.name;
        }

        public override string ToString()
        {
            return $"{name} ({category}) x{quantity} | exp:{expirationDate}";
        }
    }
}
