using System;
using System.Collections.Generic;
using System.Text;
using WebAPI.Domain.Interfaces;
using WebAPI.Domain.Models;

namespace WebAPI.Infrastructure
{
    public class ProductRepository<T> : IProductRepository<T>
    {

        private IEnumerable<Product> _products;
        public ProductRepository()
        {
            _products = new List<Product>()
            {
                new Product { Id = 1, Name = "PRuduct A", Price = 10.99m, InStock = true },
                new Product { Id = 2, Name = "product b", Price = 9.99m, InStock = false}
            };
            
        }

        public void CreateProduct(Product product)
        {
            _products.Append(product);
        }

        public void DeleteProduct(int productId)
        {
            var modified = _products.Where(p => p.Id != productId).ToList();

            _products = modified;
        }

        public IEnumerable<Product> GetAll()
        {
            return _products;
        }

        public Product GetProduct(int id)
        {
            return _products.SingleOrDefault(p => p.Id == id) ?? throw new Exception("Product not found");
        }

        public Product UpdateProduct(int id, T FieldToUpdate)
        {
            Product productToUpdate = _products.SingleOrDefault(p => p.Id == id) ?? throw new Exception("Product not found");

            switch (FieldToUpdate)
            {
                case int newId:
                    productToUpdate.Id = newId;
                    break;
                case string newName:
                    productToUpdate.Name = newName;
                    break;
                case decimal newPrice:
                    productToUpdate.Price = newPrice;
                    break;
                case bool newInStock:
                    productToUpdate.InStock = newInStock;
                    break;
                default:
                    throw new ArgumentException("Unsupported field type", nameof(FieldToUpdate));
            }


            return productToUpdate;
        }
    }
}
