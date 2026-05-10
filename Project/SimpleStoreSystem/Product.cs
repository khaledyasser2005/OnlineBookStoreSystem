using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

using System.Text;
using System.Threading.Tasks;

namespace SimpleStoreSystem
{
    public class Product
    {
        public int Id { get; }
        public string Name { get; set; }
        public int Price { get; set; }
        public int StockQuantity { get; set; }
        public Product(int _Id, string _Name, int _Price, int _StockQuantity)
        {
            Id = _Id;
            Name = _Name;
            Price = _Price;
            StockQuantity = _StockQuantity;
        }
        public Product()
        {

        }

        public static List<Product> StoreProducts = new List<Product> { new Product(1, "Learn To Say No", 50, 3),
               new Product(2, "Rich Dad PoorDad", 75, 1),new Product(3, "Debugging Rules", 99, 5),
               new Product(4, "Secret Habits", 15, 8),new Product(5, "Problem Solving Roadmaps", 55, 41)
         };

        static public void ListProducts()
        {
            Console.WriteLine("\nStore Products: ");
            foreach (Product p in StoreProducts)
            {
                Console.WriteLine("============================");
                Console.WriteLine("Book Id : " + p.Id);
                Console.WriteLine("Book Name: " + p.Name);
                Console.WriteLine("Book Price: " + p.Price);
                Console.WriteLine("Stock Quantity: " + p.StockQuantity);
            }
            Console.WriteLine("============================");
        }
    }
}