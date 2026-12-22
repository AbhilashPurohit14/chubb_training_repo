using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Inventory
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        private int AvailableQuantity = 50;

        public int AddStock(int quantity)
        {
            if(quantity <= 0)
            {
                return AvailableQuantity;
            }
            AvailableQuantity += quantity;
            return AvailableQuantity;
        }
        public int RemoveStock(int quantity)
        {
            if (quantity <= 0 || quantity > AvailableQuantity)
            {
                return AvailableQuantity;
            }
            AvailableQuantity -= quantity;
            return AvailableQuantity;
        }
        public void DisplayStock()
        {
            Console.WriteLine($"ItemId: {ItemId}, ItemName: {ItemName}, AvailableQuantity: {AvailableQuantity}");
        }

    }
}
