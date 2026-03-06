using System;
using System.Collections.Generic;
using System.Text;
using WebAPI.Domain.Models;

namespace WebAPI.Domain.Interfaces
{
    public interface IProductRepository<T>
    {
        IEnumerable<Product> GetAll();

        Product GetProduct(int id);

        void CreateProduct(Product product);

        void DeleteProduct(int productId);

        Product UpdateProduct(int id, T FieldToUpdate);
    }
}
