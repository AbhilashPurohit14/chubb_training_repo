using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Library
    {
        private int availableBooks;
        public int AvailableBooks
        {
            get
            {
                return availableBooks;
            }
        }
        public void AddBooks(int quantity)
        {
            if (quantity > 0)
            {
                availableBooks += quantity;
            }
            else
            {
                Console.WriteLine("Invalid quantity.");
            }
        }
        public void BorrowBooks(int quantity)
        {
            if (quantity > 0 && quantity <= availableBooks)
            {
                availableBooks -= quantity;
            }
            else
            {
                Console.WriteLine("Invalid quantity or not enough books available.");
            }
        }

    }
}
