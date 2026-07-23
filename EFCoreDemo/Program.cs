#region addProducts

using EFCoreDemo.Data;
using EFCoreDemo.Models;

using EFCoreDemoContext context = new EFCoreDemoContext();

Product veggieSpecial = new Product()
{
    Name = "Veggie Special Pizza",
    Price = 9.99M
};
context.Products.Add(veggieSpecial);

Product deluxeMeat = new Product()
{
    Name = "Deluxe Meat Pizza",
    Price = 12.99M
};
context.Add(deluxeMeat);

context.SaveChanges();

#endregion

#region displayProducts

var products = context.Products
                    .Where(p => p.Price > 10.00M)
                    .OrderBy(p => p.Name);


foreach (Product p in products)
{
    Console.WriteLine($"Id:    {p.Id}");
    Console.WriteLine($"Name:  {p.Name}");
    Console.WriteLine($"Price: {p.Price}");
    Console.WriteLine(new string('-', 20));
}

#endregion

#region linqProduct

var products_w2 = from product in context.Products
               where product.Price > 10.00M
               orderby product.Name
               select product;

#endregion

#region updateProduct

var veggieSpecial_w2 = context.Products
                       .Where(p => p.Name == "Veggie Special Pizza")
                       .FirstOrDefault();

if (veggieSpecial_w2 is Product)
{
    veggieSpecial_w2.Price = 10.99M;
}

context.SaveChanges();

#endregion