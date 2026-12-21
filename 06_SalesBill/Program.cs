using System;

namespace SalesBill
{
    interface IBill
    {
        void Input();
        void Display();
    }

    class SalesBill : IBill
    {
        int billNo, qty;
        string customer, product;
        double price;

        public void Input()
        {
            Console.Write("Bill No: ");
            billNo = int.Parse(Console.ReadLine());
            Console.Write("Customer: ");
            customer = Console.ReadLine();
            Console.Write("Product: ");
            product = Console.ReadLine();
            Console.Write("Quantity: ");
            qty = int.Parse(Console.ReadLine());
            Console.Write("Price: ");
            price = double.Parse(Console.ReadLine());
        }
        public void Display()
        {
            Console.WriteLine("\n--- SALES BILL ---");
            Console.WriteLine("Bill No: " + billNo);
            Console.WriteLine("Customer: " + customer);
            Console.WriteLine("Product: " + product);
            Console.WriteLine("Total: Rs." + qty * price);
        }
    }

    class Program
    {
        static void Main()
        {
            IBill b = new SalesBill();
            b.Input();
            b.Display();
            Console.ReadLine();
        }
    }
}
