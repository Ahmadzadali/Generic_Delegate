using Generic_Delegate.Exception;
using Generic_Delegate.Models;

namespace Generic_Delegate.Services;

public class ProductService : IBaseService<Product>
{
    private List<Product> _products = new List<Product>();
   
    public void Delete(int id)
    {
        DeleteDelegate<Product> deleteDelegate = (id) =>
        {
            var product = _products.FirstOrDefault(c => c.Id == id);
            if (product == null)
                throw new NotFoundException("Product is not found");
            _products.Remove(product);
            Console.WriteLine("Product has been deleted");
        };
        deleteDelegate(id);
    }
    

    public List<Product> GetAll()
    {
        GetAllDelegate<Product> getAllDelegate = () =>
        {
            return _products;
        };
        return getAllDelegate();
    }

    public Product GetById(int id)
    {
        var getByIdDelegate = new GetByIdDelegate<Product>((id) =>
        {
            var product = _products.FirstOrDefault(c => c.Id == id);
            if (product == null)
                throw new NotFoundException("Product is not found");
            return product;

        });
        return getByIdDelegate(id);
    }
    
    public List<Product> Search(Predicate<Product> predicate)
    {
        SearchDelegate<Product> searchDelegate = (predicate) =>
        {
            var result1 = _products.FindAll(predicate);
            if (result1.Count == 0)
                throw new NotFoundException("No products found for searching");
            return _products.FindAll(predicate);
        };
        return searchDelegate(predicate);
    }
}
