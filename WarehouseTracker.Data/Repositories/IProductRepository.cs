using System;
using System.Collections.Generic;
using System.Text;
using WarehouseTracker.Entities.Models;

namespace WarehouseTracker.Data.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task UpdateAsync(Product product);
    }
}
