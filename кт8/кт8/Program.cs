using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace кт8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200 },
                new Product { Id = 2, Name = "Mouse", Category = "Electronics", Price = 30 },
                new Product { Id = 3, Name = "Chair", Category = "Furniture", Price = 150 },
                new Product { Id = 4, Name = "Table", Category = "Furniture", Price = 300 },
                new Product { Id = 5, Name = "Keyboard", Category = "Electronics", Price = 80 },
                new Product { Id = 6, Name = "Monitor", Category = "Electronics", Price = 400 },
            };

            var orders = new List<Order>
            {
                new Order { Id = 1, CustomerName = "Alex", ProductId = 1, Quantity = 1 },
                new Order { Id = 2, CustomerName = "Maria", ProductId = 2, Quantity = 3 },
                new Order { Id = 3, CustomerName = "Alex", ProductId = 3, Quantity = 2 },
                new Order { Id = 4, CustomerName = "John", ProductId = 4, Quantity = 1 },
                new Order { Id = 5, CustomerName = "Maria", ProductId = 5, Quantity = 2 },
                new Order { Id = 6, CustomerName = "John", ProductId = 2, Quantity = 5 },
                new Order { Id = 7, CustomerName = "Alex", ProductId = 5, Quantity = 1 },
            };

            var expensiveProducts = products
                .Where(p => p.Price > 100)
                .OrderByDescending(p => p.Price)
                .ToList();
            foreach ( var product in expensiveProducts )
            {
                Console.WriteLine( $"{product.Name}: {product.Price}" );
            }
            var sortedProductNames = products
                .Select(p => p.Name)
                .OrderBy(name => name, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
            var sorted = products.OrderBy(p => p.Name).ToList();
            foreach (var p in sorted)
            {
                Console.WriteLine($"{p.Name}");
            }
            var uniqueCustomers = orders
                .Select(o => o.CustomerName)
                .Distinct()
                .ToList();
            var categoryStats = products
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Count = g.Count(),
                    AveragePrice = g.Average(p => p.Price),
                })
                .ToList();
            foreach (var stat in categoryStats)
            {
                Console.WriteLine($"{stat.Category}: шт. - {stat.Count}, ср.цена - {stat.AveragePrice:F2}");
            }
            var orderDetails = orders
                .Join(
                products,
                order => order.ProductId,
                product => product.Id,
                (order, product) => new
                {
                Customer = order.CustomerName,
                ProductName = product.Name,
                Quantity = order.Quantity,
                TotalCost = Convert.ToDecimal(product.Price) * Convert.ToDecimal(order.Quantity)
                }
                )
                .ToList();
            foreach (var item in orderDetails)
            {
                Console.WriteLine($"{item.Customer} купил {item.ProductName} ({item.Quantity} шт.) на сумму {item.TotalCost}");
            }
        }
    }

    public class Product
    {
        int id;
        string name;
        string category;
        decimal price;
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string Category
        {
            get { return category; }
            set { category = value; }
        }
        public decimal Price
        {
            get { return price; }
            set { price = value; }
        }
    }
        public class Order
        {
        int id;
        string customerName;
        int productId;
        int quantity;
            public int Id
            {
                get { return id; }
                set { id = value; }
            }
            public string CustomerName
            {
                get { return customerName; }
                set { customerName = value; }
            }
            public int ProductId
            {
                get { return productId; }
                set { productId = value; }
            }
            public int Quantity
            {
                get { return quantity; }
                set { quantity = value; }
            }


        }
}
