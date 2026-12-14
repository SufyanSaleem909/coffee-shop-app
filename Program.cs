using System;
using System.Collections.Generic;
namespace CoffeeShopRefactoringApp
{
    public interface ICoffeeOrderService
    {
        void AddOrder(string itemName, double price, int quantity);
        double CalculateTotal();
        void PrintReceipt();
    }

    public class CoffeeOrder
    {
        private string itemName;
        private double unitPrice;
        private int quantity;

        public CoffeeOrder(string itemName, double unitPrice, int quantity)
        {
            this.itemName = itemName;
            this.unitPrice = unitPrice;
            this.quantity = quantity;
        }

        public string ItemName => itemName;
        public double UnitPrice => unitPrice;
        public int Quantity => quantity;

        public double GetSubtotal()
        {
            return unitPrice * quantity;
        }
    }

    public class CoffeeShopManager : ICoffeeOrderService
    {
        private string shopName;
        private readonly List<CoffeeOrder> orders = new List<CoffeeOrder>();

        public CoffeeShopManager(string shopName)
        {
            this.shopName = shopName;
        }

        public string ShopName => shopName;

        public void AddOrder(string itemName, double price, int quantity)
        {
            ValidateOrderInput(itemName, price, quantity);
            orders.Add(new CoffeeOrder(itemName, price, quantity));
        }

        public double CalculateTotal()
        {
            double total = 0;
            foreach (var order in orders)
            {
                total += order.GetSubtotal();
            }
            return total;
        }

        public void PrintReceipt()
        {
            Console.WriteLine($"=== {shopName} Receipt ===");
            foreach (var order in orders)
            {
                Console.WriteLine($"{order.ItemName} x{order.Quantity} = {order.GetSubtotal():0.00}");
            }
            Console.WriteLine($"Total Amount: {CalculateTotal():0.00}");
        }

        private void ValidateOrderInput(string itemName, double price, int quantity)
        {
            if (string.IsNullOrWhiteSpace(itemName))
            {
                throw new ArgumentException("Item name cannot be empty.");
            }
            if (price <= 0)
            {
                throw new ArgumentException("Price must be greater than zero.");
            }
            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity must be at least 1.");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            ICoffeeOrderService coffeeShop = new CoffeeShopManager("Bean & Brew");

            coffeeShop.AddOrder("Espresso", 350, 2);
            coffeeShop.AddOrder("Cappuccino", 480, 1);

            coffeeShop.PrintReceipt();
        }
    }
}