using System;
using Minish.Enums;

namespace Minish.Models
{
    public class Book
    {
        private string _name;
        private int _stock;

        public string Id { get; set; } = Guid.NewGuid().ToString().Substring(0, 8);

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Book name cannot be empty!");
                _name = value;
            }
        }

        public string Author { get; set; }

        public int Stock
        {
            get => _stock;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Stock cannot be negative!");
                _stock = value;
            }
        }

        public BookStatus Status { get; set; } = BookStatus.Available;
        public MainCategory MainCat { get; set; }
        public SubCategory SubCat { get; set; }

        // World of Books xüsusi xassələri
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int SalesCount { get; set; } = 0;

        public void PrintInfo()
        {
            string stockDisplay = Stock == 0 ? "Out of Stock" : Stock.ToString();
            Console.WriteLine($"ID: {Id} | Name: {Name} | Author: {Author} | Menu: {MainCat} -> {SubCat} | Price: £{Price:F2} | Stock: {stockDisplay} | Status: {Status}");
        }
    }
}