using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Depedency_Injection_Assignments
{
    public interface IProductRepository
    {
        public List<string> GetAllProducts();
        public void AddProduct(string name);
    }

    public class InMemoryProductRepository : IProductRepository
    {
        private List<string> _products = new List<string>();
        public List<string> GetAllProducts()
        {
            return _products;
        }
        public void AddProduct(string name)
        {
            _products.Add(name);
            Console.WriteLine($"InMemory Product '{name}' added successfully.");
        }
    }

    public class SqlProductRepository : IProductRepository
    {
        public List<string> GetAllProducts()
        {
            // Simulate fetching products from a SQL database
            return new List<string> { "SQL Product 1", "SQL Product 2" };
        }
        public void AddProduct(string name)
        {
            // Simulate adding a product to a SQL database
            Console.WriteLine($"SQL Product '{name}' added successfully.");
        }
    }

    public class ProductService : IProductRepository
    {
        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public List<string> GetAllProducts()
        {
            return _productRepository.GetAllProducts();
        }
        public void AddProduct(string name)
        {
            _productRepository.AddProduct(name);
        }
    }
}
