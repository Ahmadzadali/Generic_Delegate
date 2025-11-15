using Generic_Delegate.Exception;
using Generic_Delegate.Models;
using System.Linq.Expressions;

namespace Generic_Delegate.Services;

public class CategoryService : IBaseService<Category>
{
    private List<Category> _categories = new List<Category>();
    public void Delete(int id)
    {
        DeleteDelegate<Category> deleteDelegate = (id) =>
        {
            var category = _categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
                throw new NotFoundException("Category is not found");
            _categories.Remove(category);
            Console.WriteLine("Category has been deleted");
        };
        deleteDelegate(id);
    }

    public List<Category> GetAll()
    {
        GetAllDelegate<Category> getAllDelegate = () =>
        {
            return _categories;
        };
        return getAllDelegate();
    }

    public Category GetById(int id)
    {
        var getByIdDelegate = new GetByIdDelegate<Category>((id) =>
        {
            var category =_categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
                throw new NotFoundException("Category is not found");
            return category;

        });
        return getByIdDelegate(id);
    }
    public List<Category> Search(Predicate<Category> predicate)
    {
        SearchDelegate<Category> searchDelegate = (predicate) =>
        {
            var result = _categories.FindAll(predicate);
            if (result.Count == 0)
                throw new NotFoundException("No categories found the search");
            return _categories.FindAll(predicate);
        };
        return searchDelegate(predicate);
    }
}
