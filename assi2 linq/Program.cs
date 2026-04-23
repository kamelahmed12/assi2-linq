namespace assi2_linq
{
    public class Product
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
    }

    public class Order
    {
        public string CustomerID { get; set; }
        public DateTime OrderDate { get; set; }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> ProductList = new List<Product>
        {
            new Product { Name = "Salmon", Category = "Seafood", UnitPrice = 25, UnitsInStock = 10 },
            new Product { Name = "Shrimp", Category = "Seafood", UnitPrice = 18, UnitsInStock = 0 },
            new Product { Name = "Tuna", Category = "Seafood", UnitPrice = 30, UnitsInStock = 15 },
            new Product { Name = "Soda", Category = "Beverages", UnitPrice = 12, UnitsInStock = 50 },
            new Product { Name = "Juice", Category = "Beverages", UnitPrice = 15, UnitsInStock = 5 },
            new Product { Name = "Sugar", Category = "Condiments", UnitPrice = 8, UnitsInStock = 20 },
            new Product { Name = "Salt", Category = "Condiments", UnitPrice = 5, UnitsInStock = 0 },
            new Product { Name = "Tea", Category = "Beverages", UnitPrice = 22, UnitsInStock = 30 },
            new Product { Name = "Chai", Category = "Beverages", UnitPrice = 19, UnitsInStock = 25 },
            new Product { Name = "Chang", Category = "Beverages", UnitPrice = 20, UnitsInStock = 40 }
        };

            List<Order> OrderList = new List<Order>
        {
            new Order { CustomerID = "ALFKI", OrderDate = new DateTime(1996, 5, 10) },
            new Order { CustomerID = "ANATR", OrderDate = new DateTime(1997, 8, 15) },
            new Order { CustomerID = "ANTON", OrderDate = new DateTime(1998, 3, 20) },
            new Order { CustomerID = "BERGS", OrderDate = new DateTime(1997, 12, 5) }
        };

            // 1
            Console.WriteLine("1. Get all products from the Seafood category:");
            var seafood = ProductList.Where(p => p.Category == "Seafood");
            foreach (var p in seafood)
                Console.WriteLine($"   {p.Name} - {p.UnitPrice}");

            // 2
            Console.WriteLine("\n2. Get a list of only the product names:");
            var namesOnly = ProductList.Select(p => p.Name);
            foreach (var name in namesOnly)
                Console.WriteLine($"   {name}");

            // 3
            Console.WriteLine("\n3. Sort all products by UnitPrice (ascending):");
            var byPrice = ProductList.OrderBy(p => p.UnitPrice);
            foreach (var p in byPrice)
                Console.WriteLine($"   {p.Name} - {p.UnitPrice}");

            // 4
            Console.WriteLine("\n4. Get all products where UnitPrice is between 10 and 30:");
            var priceRange = ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);
            foreach (var p in priceRange)
                Console.WriteLine($"   {p.Name} - {p.UnitPrice}");

            // 5
            Console.WriteLine("\n5. Get all products that are in stock and belong to Condiments category:");
            var inStockCond = ProductList.Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");
            foreach (var p in inStockCond)
                Console.WriteLine($"   {p.Name} - {p.UnitsInStock} in stock");

            // 6
            Console.WriteLine("\n6. Create a new anonymous type with Name, Price, StockStatus:");
            var anonymous = ProductList.Select(p => new
            {
                Name = p.Name,
                Price = p.UnitPrice,
                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            });
            foreach (var p in anonymous)
                Console.WriteLine($"   {p.Name} - {p.Price} - {p.StockStatus}");

            // 7
            Console.WriteLine("\n7. Print each product's name along with its position (1-based):");
            var withPosition = ProductList.Select((p, idx) => new { Position = idx + 1, p.Name });
            foreach (var item in withPosition)
                Console.WriteLine($"   {item.Position}. {item.Name}");

            // 8
            Console.WriteLine("\n8. Sort by Category ascending, then by UnitPrice descending:");
            var multiSort = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            foreach (var p in multiSort)
                Console.WriteLine($"   {p.Category} - {p.Name} - {p.UnitPrice}");

            // 9
            Console.WriteLine("\n9. Get all products from Beverages category, sorted by UnitsInStock descending:");
            var beverages = ProductList.Where(p => p.Category == "Beverages")
                                       .OrderByDescending(p => p.UnitsInStock);
            foreach (var p in beverages)
                Console.WriteLine($"   {p.Name} - {p.UnitsInStock} in stock");

            // 10
            Console.WriteLine("\n10. Query syntax - orders placed in 1997 or later:");
            var orders1997 = from o in OrderList
                             where o.OrderDate.Year >= 1997
                             select new { o.CustomerID, o.OrderDate };
            foreach (var o in orders1997)
                Console.WriteLine($"   {o.CustomerID} - {o.OrderDate:yyyy-MM-dd}");

            // 11
            Console.WriteLine("\n11. Show position number alongside ProductName:");
            var positions = ProductList.Select((p, i) => $"{i + 1}. {p.Name}");
            foreach (var item in positions)
                Console.WriteLine($"   {item}");

            // 12
            Console.WriteLine("\n12. Sort by word length then by case-insensitive order:");
            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var sortedWords = Arr.OrderBy(w => w.Length)
                                 .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
            foreach (var word in sortedWords)
                Console.WriteLine($"   {word}");

            // 13
            Console.WriteLine("\n13. Get all strings whose second letter is 'i', reversed order:");
            string[] wordsArray = { "hi", "sir", "ii", "fail", "big", "aim", "digital", "time" };
            var result = wordsArray.Where(w => w.Length >= 2 && w[1] == 'i').Reverse();
            foreach (var item in result)
                Console.WriteLine($"   {item}");

        }
    }
}
