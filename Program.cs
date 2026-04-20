using C__ADV.Models;
using C__ADV.ProductService;

namespace C__ADV
{
    internal class Program
    {

        static void Main(string[] args)
        {
            var productService = new ProductServices();
        
            var catalog = ProductCatalog.Catalog();

            Func<Product, bool> isElectronics = p => p.Category == "Electronics";
            Console.WriteLine("--- Electronics ---");

            var elec = productService.SearchProducts(catalog, isElectronics);
            foreach (var e in elec)
            {
                Console.WriteLine($"{e.Name} - ${e.Price} (Stock: {e.Stock})");
            }



            Func<Product, bool> isUnder50 = p => p.Price < 50;
            Console.WriteLine("\n--- Under $50 ---");

            var under50 = productService.SearchProducts(catalog, isUnder50);
            foreach (var u in under50)
            {
                Console.WriteLine($"{u.Name} - ${u.Price} (Stock: {u.Stock})");
            }


            Func<Product, bool> isInStock = p => p.Stock > 0;
            Console.WriteLine("\n--- In Stock ---");

            var inStock = productService.SearchProducts(catalog, isInStock);
            foreach (var i in inStock)
            {
                Console.WriteLine($"{i.Name} - ${i.Price} (Stock: {i.Stock})");
            }



            Func<Product, bool> isClothing = p => p.Category == "Clothing" && p.Price < 100;
            Console.WriteLine("\n--- Clothing Under $100 ---");

            var clothing = productService.SearchProducts(catalog, isClothing);
            foreach (var c in clothing)
            {
                Console.WriteLine($"{c.Name} - ${c.Price} (Stock: {c.Stock})");
            }

            Action<Product> printShort = p => Console.WriteLine($"{p.Name} - ${p.Price}");
            Console.WriteLine("\n--- Short Report ---");

            productService.PrintReport(catalog, printShort);


            Action<Product> printDetailes = p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}");
            Console.WriteLine("\n--- Detailed Report ---");

            productService.PrintReport(catalog, printDetailes);

            Func<Product, string> Summary = p => $"{p.Name} (${p.Price})";
            Console.WriteLine("\n--- Summary List ---");

            var summaryList = productService.TransformProducts(catalog, Summary);
            foreach (var i in summaryList)
                Console.WriteLine(i);


            Func<Product, string> PriceLabel = p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Afforadable")}";
            Console.WriteLine("\n--- Price Labels ---");

            var labels = productService.TransformProducts(catalog, PriceLabel);
            foreach (var i in labels)
                Console.WriteLine(i);



            Console.WriteLine("\n--- Low-Stock Alter ---");
            Predicate<Product> isLowStock = p => p.Stock < 20;
            var lowStock = productService.FilterProducts(catalog, isLowStock);
            foreach(var i in lowStock)
            {
                Console.WriteLine($"[LOW SROCK] {i.Name}: only {i.Stock} left!");
            }

        }
    }
}
