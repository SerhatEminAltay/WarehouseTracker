using System;
using System.Collections.Generic;
using System.Text;
using WarehouseTracker.Entities.DTOs;

namespace WarehouseTracker.Business.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
    }
}
