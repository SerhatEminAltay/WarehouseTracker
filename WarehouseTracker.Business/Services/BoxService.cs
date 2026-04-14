using System;
using System.Collections.Generic;
using System.Text;
using WarehouseTracker.Data.Repositories;
using WarehouseTracker.Entities.DTOs;
using WarehouseTracker.Entities.Enums;

namespace WarehouseTracker.Business.Services
{
    public class BoxService : IBoxService
    {
        private readonly IBoxRepository _boxRepository;
        private readonly IProductRepository _productRepository;

        public BoxService(IBoxRepository boxRepository, IProductRepository productRepository)
        {
            _boxRepository = boxRepository;
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<BoxDto>> GetAllBoxesAsync()
        {
            var boxes = await _boxRepository.GetAllAsync();

            return boxes.Select(b => new BoxDto
            {
                Id = b.Id,
                BoxCode = b.BoxCode,
                CreatedAt = b.CreatedAt,
                Status = b.Status.ToString(),
                Products = b.Products.Select(p => new ProductDto
                {
                    Id = p.Id,
                    ProductCode = p.ProductCode,
                    ProductName = p.ProductName,
                    BoxId = p.BoxId,
                    BoxCode = b.BoxCode
                }).ToList()
            });
        }

        public async Task AssignProductToBoxAsync(int boxId, int productId)
        {
            // Kutu var mı?
            var box = await _boxRepository.GetByIdAsync(boxId);
            if (box == null)
                throw new Exception($"ID'si {boxId} olan kutu bulunamadı.");

            // Ürün var mı?
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
                throw new Exception($"ID'si {productId} olan ürün bulunamadı.");

            // Ürün zaten başka bir kutuda mı?
            if (product.BoxId != null && product.BoxId != boxId)
                throw new Exception($"{product.ProductName} ürünü zaten başka bir kutuda bulunuyor.");

            // Ata
            product.BoxId = boxId;
            await _productRepository.UpdateAsync(product);
        }

        public async Task UpdateBoxStatusAsync(int boxId, int status)
        {
            // Geçerli bir durum mu?
            if (!Enum.IsDefined(typeof(BoxStatus), status))
                throw new Exception("Geçersiz kutu durumu.");

            // Kutu var mı?
            var box = await _boxRepository.GetByIdAsync(boxId);
            if (box == null)
                throw new Exception($"ID'si {boxId} olan kutu bulunamadı.");

            box.Status = (BoxStatus)status;
            await _boxRepository.UpdateAsync(box);
        }

        public async Task<ShipmentSummaryDto> GetShipmentSummaryAsync()
        {
            var boxes = await _boxRepository.GetAllAsync();

            return new ShipmentSummaryDto
            {
                KoliTamam = boxes.Count(b => b.Status == BoxStatus.KoliTamam),
                KoliHazir = boxes.Count(b => b.Status == BoxStatus.KoliHazir),
                KoliSevkEdilmis = boxes.Count(b => b.Status == BoxStatus.KoliSevkEdilmis)
            };
        }
    }
}
