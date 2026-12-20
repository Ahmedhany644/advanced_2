
namespace Advanced2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region starter_code
            // Starter Code: Data Models & Product Catalog
            // 1. Product Model
            // 2. Product Catalog (shared by all the tasks below)

            //SOLUTION

            //public class Product
            //{
            //    public int Id { get; set; }
            //    public string Name { get; set; }
            //    public string Category { get; set; } // "Electronics", "Clothing", "Food", "Books"
            //    public double Price { get; set; }
            //    public int Stock { get; set; }
            //}
            //
            //List<Product> catalog = new()
            //{
            //    new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
            //    new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
            //    new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
            //    new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
            //    new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
            //    new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
            //    new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
            //    new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
            //    new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
            //    new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
            //};

            #endregion

            #region task_01
            // Task 01 : Smart Product Search
            // Write a single method called SearchProducts that accepts two parameters:
            // 1. The product list (List<Product>)
            // 2. A delegate representing the filter condition (Func<Product, bool>)
            // The method should return a List containing only the products that satisfy the condition.
            // Then, call this method four times with different lambda expressions to perform the following searches:
            // 1. All Electronics products
            // 2. Products cheaper than $50
            // 3. Products that are in stock (Stock > 0)
            // 4. Clothing products under $100

            //SOLUTION

            //// Func<Product, bool>: the filter takes a Product and RETURNS a bool (true = keep it),
            //// so one method works for any condition without being modified.
            //static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
            //{
            //    List<Product> result = new List<Product>();
            //    foreach (Product product in products)
            //    {
            //        if (filter(product))
            //        {
            //            result.Add(product);
            //        }
            //    }
            //    return result;
            //}
            //
            //static void PrintProducts(List<Product> products)
            //{
            //    foreach (Product product in products)
            //    {
            //        Console.WriteLine($"{product.Name} - ${product.Price} (Stock: {product.Stock})");
            //    }
            //}
            //
            //Console.WriteLine("--- Electronics ---");
            //PrintProducts(SearchProducts(catalog, p => p.Category == "Electronics"));
            //
            //Console.WriteLine("\n--- Under $50 ---");
            //PrintProducts(SearchProducts(catalog, p => p.Price < 50));
            //
            //Console.WriteLine("\n--- In Stock ---");
            //PrintProducts(SearchProducts(catalog, p => p.Stock > 0));
            //
            //Console.WriteLine("\n--- Clothing Under $100 ---");
            //PrintProducts(SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100));

            #endregion

            #region task_03_1
            // Task 03 : Custom Report Generator
            // 3.1 Print Reports
            // Write a method called PrintReport that accepts the product list and an Action.
            // The method loops through all products and calls the action on each one.
            // The caller decides what to print by passing a lambda.
            // Scenario 1 Short Report: Print each product as Name - $Price
            // Scenario 2 Detailed Report: Print each product as [Category] Name | Price: $X | Stock: Y

            //SOLUTION

            //// Action<Product>: takes a Product and returns nothing (void), because we only want
            //// to DO something with each product (print it), not get a value back.
            //static void PrintReport(List<Product> products, Action<Product> printAction)
            //{
            //    foreach (Product product in products)
            //    {
            //        printAction(product);
            //    }
            //}
            //
            //Console.WriteLine("--- Short Report ---");
            //PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));
            //
            //Console.WriteLine("\n--- Detailed Report ---");
            //PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

            #endregion

            #region task_03_2
            // 3.2 Transform Products
            // Write a method called TransformProducts that accepts the product list and a Func.
            // The method returns a List by applying the function to each product.
            // Scenario 3 Summary List: Transform each product into a string like "Laptop ($1200)". Print all results.
            // Scenario 4 Price Label: Transform each product into "Expensive!" if Price > $100,
            // or "Affordable" otherwise. Print each as Name: Label.

            //SOLUTION

            //// Func<Product, string>: takes a Product and RETURNS a string (the transformed value),
            //// so the caller decides how each product is converted.
            //static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
            //{
            //    List<string> result = new List<string>();
            //    foreach (Product product in products)
            //    {
            //        result.Add(transform(product));
            //    }
            //    return result;
            //}
            //
            //Console.WriteLine("--- Summary List ---");
            //List<string> summaries = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            //foreach (string summary in summaries)
            //{
            //    Console.WriteLine(summary);
            //}
            //
            //Console.WriteLine("\n--- Price Labels ---");
            //List<string> labels = TransformProducts(catalog, p => p.Price > 100 ? "Expensive!" : "Affordable");
            //for (int i = 0; i < catalog.Count; i++)
            //{
            //    Console.WriteLine($"{catalog[i].Name}: {labels[i]}");
            //}

            #endregion

            #region task_03_3
            // 3.3 Filter Products
            // Write a method called FilterProducts that accepts the product list and a Predicate.
            // The method returns a List of products that match the condition.
            // Scenario 5 Low-Stock Alert: Find products with Stock < 20 and print an alert
            // for each in the format: [LOW STOCK] Name: only X left!

            //SOLUTION

            //// Predicate<Product>: a built-in delegate that takes a Product and returns bool.
            //// Same idea as Func<Product, bool>, but designed specifically for "does it match?" conditions.
            //static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
            //{
            //    List<Product> result = new List<Product>();
            //    foreach (Product product in products)
            //    {
            //        if (condition(product))
            //        {
            //            result.Add(product);
            //        }
            //    }
            //    return result;
            //}
            //
            //Console.WriteLine("--- Low-Stock Alert ---");
            //List<Product> lowStock = FilterProducts(catalog, p => p.Stock < 20);
            //foreach (Product product in lowStock)
            //{
            //    Console.WriteLine($"[LOW STOCK] {product.Name}: only {product.Stock} left!");
            //}

            #endregion
        }
    }
}
