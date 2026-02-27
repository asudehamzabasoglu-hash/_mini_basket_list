using System.Globalization;
using System.Linq.Expressions;

class Product
{
    public int Id { get; set; }
    public string productName { get; set; }
    public decimal price { get; set; }


    public Product(int id, string productName, decimal price)
    {
        this.Id = id;
        this.productName = productName;
        this.price = price;
    }


public void PrintInfo()
    {
        // formating informations
        CultureInfo cultureInfo = new CultureInfo("en-US");
        Console.WriteLine($"{Id + "-",-20} {productName,15} {price.ToString("C", cultureInfo), 15}");
        Console.WriteLine("\n");

    }



}

    class Program
{
       static void Main(string[] args)
    {
       List<Product> products = new List<Product>();
        {
            products.Add(new Product(1, "Wireless Mouse", 499.99m));
            products.Add(new Product(2, "Mechanical Keyboard", 1899.50m));
            products.Add(new Product(3, "27\" Monitor", 7499.00m));
            products.Add(new Product(4, "USB-C Cable", 149.90m));
            products.Add(new Product(5, "Laptop Stand", 899.99m));
            products.Add(new Product(6, "Noise Cancelling Headphones", 5299.00m));
            products.Add(new Product(7, "External SSD 1TB", 3499.99m));
            products.Add(new Product(8, "Gaming Chair", 8999.00m));
            products.Add(new Product(9, "Webcam HD", 1199.90m));

        };

        List<Product> Cart = new List<Product>();
        
        Console.WriteLine($"{"===== Products List  =====", 42}");
        Console.WriteLine("\n");
        Console.WriteLine($"{"Id",-20} {"Products Name",10} {"Price",15}");
        Console.WriteLine(new string('-', 60));
        foreach (var p in products) // foreach loop to iterate through the products list and print their information.
        {
            p.PrintInfo();
        }

        Console.WriteLine(new string('^', 60));

        while (true)
        {
            Console.Write("Enter the product's Id to add in the cart (If you want to quit please enter zero.): ");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 0)
            {
                   break;
            }

            Product selected = products.Find(p => p.Id == choice); // Find method to find the product by Id. // p => p.Id == choice is a lambda expression that checks if the Id of the product matches the user's choice.
            if ( selected != null)
            {
                Cart.Add(selected);
                Console.WriteLine($"{selected.productName} has added in the basket.");

            }
            else
            {
                Console.WriteLine("Product not found...");
            }
        }

        Console.WriteLine(new string('^', 60));

        decimal total = 0;
        Console.WriteLine("\n");
        Console.WriteLine($"{"==== Your Basket ====", 42}");
        Console.WriteLine("\n");
        foreach (var item in Cart) // foreach loop to iterate through the items in the cart and print their information and calculate the total price.
        {
            item.PrintInfo();
            total += item.price;
        }

        Console.WriteLine(new string('-', 50));
        Console.WriteLine($"Your Basket Amount is {total:C}");

        Console.ReadKey();
    }
}



   
