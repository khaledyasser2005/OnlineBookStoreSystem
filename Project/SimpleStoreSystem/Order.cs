using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace SimpleStoreSystem
{
    public class Order
    {
        struct OrderCard
        {
            public int OrderCardId;
            public int OrderId;
            public int ProductId;
            public int QuantityUnitPrice;
        };
        static List<OrderCard> Orders = new List<OrderCard>();

        public static int NextOrderCardId = 1;
        public static int NextOrderId = 1;

        public int Id { get; }
        public DateTime Date { get; set; }

        
        public static void DisplayTotalOrdersPrice()
        {
            int Total = 0;

            foreach (OrderCard o in Orders)
            {
                Total += o.QuantityUnitPrice;
            }

            Console.WriteLine("Total Price Of All Orders = " + Total);
        }
        
        public Order(DateTime _Date)
        {
            Date = _Date;
        }
        public Order()
        {

        }

        static void CheckList()
        {

        }
        static private Product GetBook(string _Name)
        {
            List<Product> MyList = Product.StoreProducts;

            foreach (Product p in MyList)
            {
                if (p.Name == _Name)
                {
                    if (p.StockQuantity > 0) return p;
                }
            }
            return new Product(0, "", 0, 0);
        }
        static public void MakeOrder()
        {
            Console.Write("\nPlease enter book name that you want to order : ");
            string BookName = Console.ReadLine();
            Product MyProduct = GetBook(BookName);
            if (MyProduct.Id > 0)
            {
                Console.WriteLine("Available copies of this book in the stock: " + MyProduct.StockQuantity);
                Console.Write("Please enter number of copies you want to order: ");
                int NumOfCopies = int.Parse(Console.ReadLine());
                if (NumOfCopies > MyProduct.StockQuantity)
                {
                    Console.WriteLine("The number you ordered is not available in the stock :(");
                }
                else
                {
                    OrderCard orderCard = new OrderCard();
                    orderCard.OrderCardId = NextOrderCardId++;
                    orderCard.OrderId = NextOrderId++;
                    orderCard.ProductId = MyProduct.Id;
                    orderCard.QuantityUnitPrice = NumOfCopies * MyProduct.Price;

                    Orders.Add(orderCard);

                    Console.WriteLine("Your Order Is Done !");
                    Console.WriteLine("Book Name : " + MyProduct.Name);
                    Console.WriteLine("Book Price : " + MyProduct.Price);
                    Console.WriteLine("Number of books : " + NumOfCopies);
                    Console.WriteLine("Total Price : " + orderCard.QuantityUnitPrice);

                    MyProduct.StockQuantity -= NumOfCopies;
                }
            }
            else
            {
                Console.WriteLine("The book you entered is not available in the stock!!");
            }
        }
    }
}