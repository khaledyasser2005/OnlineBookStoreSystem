using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStoreSystem
{
    internal class Program
    {
        static void ShowMainMeneu()
        {
            Console.Write("\n\t\t\t\t\t\t\t===============");
            Console.Write("\n\t\t\t\t\t\t\t  Home Screen");
            Console.Write("\n\t\t\t\t\t\t\t===============");

            Console.Write("\n\t\t\t\t\t\t\tChoose Operation");
            Console.Write("\n\t\t\t\t\t\t\t[1] Browse Products ");
            Console.Write("\n\t\t\t\t\t\t\t[2] Order Product ");
            Console.Write("\n\t\t\t\t\t\t\t[3] Display Total Orders Price ");

        }
        static void ResetScreen()
        {
            Console.Clear();
        }
        static void BrowseProducts()
        {
            Console.Write("\n\t\t\t\t\t\t\t==========================");
            Console.Write("\n\t\t\t\t\t\t\t  Browse Products Screen");
            Console.Write("\n\t\t\t\t\t\t\t==========================");
            Product.ListProducts();
        }

        static void OrderProduct()
        {
            Console.Write("\n\t\t\t\t\t\t\t==========================");
            Console.Write("\n\t\t\t\t\t\t\t  Order Products Screen");
            Console.Write("\n\t\t\t\t\t\t\t==========================");
            Order.MakeOrder();
        }
        static void Main(string[] args)
        {
            char ChoiceAgain = 'y';
            do
            {
                ResetScreen();
                ShowMainMeneu();
                int choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        {
                            ResetScreen();
                            BrowseProducts();
                            break;
                        }
                    case 2:
                        {
                            ResetScreen();
                            OrderProduct();
                            break;
                        }
                    case 3:
                        {
                            ResetScreen();
                            Order.DisplayTotalOrdersPrice();
                            break;
                        }
                }
                Console.Write("If you want to continue press [y] Otherwise press [n]");
                ChoiceAgain = char.Parse(Console.ReadLine());
            }
            while (ChoiceAgain == 'y' || ChoiceAgain == 'Y');
        }
    }
}