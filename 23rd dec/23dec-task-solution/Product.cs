using System;
using System.Collections.Generic;
using System.Text;

namespace _23dec_task_solution
{
    internal class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public override string ToString()
        {
            return $"{Name} ({Price}, Qty: {Quantity})";
        }
    }
}
