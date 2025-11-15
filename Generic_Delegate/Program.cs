using Generic_Delegate.Exception;
using Generic_Delegate.Models;
using Generic_Delegate.Services;
using System;

var categoryService = new CategoryService();
Console.WriteLine("Enter name for searching category");
string searchcategory = Console.ReadLine();
try
{
    var found = categoryService.Search(x => x.Name.Contains(searchcategory));
    Console.WriteLine("Founded categories");
    foreach (var category in found)
    {
        Console.WriteLine($"Category id:{category.Id}\nCategory name:{category.Name}");
    }
} catch(NotFoundException e ) 
{
    Console.WriteLine( e.Message );
}

var productService = new ProductService();
Console.WriteLine("Enter color for searching product");
string searchcolor = Console.ReadLine();
try
{
    var col = productService.Search(y => y.Color.Contains(searchcolor));
    Console.WriteLine("Founded products");
    foreach (var products in col)
    {
        Console.WriteLine($"Product id{products.Id}\nProduct name:{products.Name}\n Product color:{products.Color}");
    }
}catch(NotFoundException e)
{
    Console.WriteLine(e.Message);    
}

