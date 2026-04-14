using System;
using System.Collections.Generic;
using System.Text;
using WarehouseTracker.Data.Repositories;
using WarehouseTracker.Entities.DTOs;

namespace WarehouseTracker.Business.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllAsync();

            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                ProductCode = p.ProductCode,
                ProductName = p.ProductName,
                BoxId = p.BoxId,
                BoxCode = p.Box?.BoxCode
            });
        }
    }
}
