namespace ADV02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = new()
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
                new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
                new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
                new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
                new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
                new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
                new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
                new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
                new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
                new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
            };

            
            Catalog firstCatalog = new Catalog();
            List<Product> electronic_products = firstCatalog.SearchProducts(catalog, p => p.Category == "Electronics");

            Console.WriteLine("--Electronics--");
            foreach(Product product in electronic_products)
            {
                Console.WriteLine(product.ToString());
            }


            Console.WriteLine();
            Console.WriteLine("--$Under 50--");
            List<Product> under50_products = firstCatalog.SearchProducts(catalog, p => p.Price < 50);
            foreach(Product product in under50_products)
            {
                Console.WriteLine(product.ToString());
            }

            Console.WriteLine();
            Console.WriteLine("--In Stock--");
            List<Product> inStock_products = firstCatalog.SearchProducts(catalog, p => p.Stock > 0);
            foreach (Product product in inStock_products)
            {
                Console.WriteLine(product.ToString());
            }

            Console.WriteLine();
            Console.WriteLine("--$Under 100--");
            List<Product> under100_products = firstCatalog.SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);
            foreach (Product product in under100_products)
            {
                Console.WriteLine(product.ToString());
            }

            Console.WriteLine();
            Console.WriteLine("--Short Report--");
            firstCatalog.PrintReport(catalog, p => Console.WriteLine($"{p.Name} -- ${p.Price}"));


            Console.WriteLine();
            Console.WriteLine("--Detailed Report--");
            firstCatalog.PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock:{p.Stock}"));

            Console.WriteLine();
            Console.WriteLine("--Summary List--");

            List <string> list = firstCatalog.TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            foreach (string product in list)
            { Console.WriteLine(product); }


            Console.WriteLine();
            Console.WriteLine("--Price Label--");
            List<string> price_list = firstCatalog.TransformProducts(catalog,firstCatalog.transformPrice);
            foreach (string product in price_list)
            { Console.WriteLine(product); }


            Console.WriteLine();
            Console.WriteLine("--Low Stock Alert--");
            List<Product> LowStock_products = firstCatalog.FilterProducts(catalog, p => p.Stock < 20);
            foreach (Product p in LowStock_products)
            { 
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!"); 
            }









        }
    }
}



