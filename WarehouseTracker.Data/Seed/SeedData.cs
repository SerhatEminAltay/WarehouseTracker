using System;
using System.Collections.Generic;
using System.Text;
using WarehouseTracker.Data.Context;
using WarehouseTracker.Entities.Enums;
using WarehouseTracker.Entities.Models;

namespace WarehouseTracker.Data.Seed
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext context)
        {
            // Zaten veri varsa tekrar ekleme
            if (context.Products.Any() || context.Boxes.Any())
                return;

            var boxes = new List<Box>
            {
                new Box { BoxCode = "KUT001", CreatedAt = DateTime.UtcNow, Status = BoxStatus.KoliTamam },
                new Box { BoxCode = "KUT002", CreatedAt = DateTime.UtcNow, Status = BoxStatus.KoliHazir },
                new Box { BoxCode = "KUT003", CreatedAt = DateTime.UtcNow, Status = BoxStatus.KoliSevkEdilmis },
                new Box { BoxCode = "KUT004", CreatedAt = DateTime.UtcNow, Status = BoxStatus.KoliTamam }
            };

            context.Boxes.AddRange(boxes);
            context.SaveChanges();

            var products = new List<Product>
            {
                // KUT001'e atanmış ürünler
                new Product { ProductCode = "P001", ProductName = "Laptop", BoxId = boxes[0].Id },
                new Product { ProductCode = "P002", ProductName = "Mouse", BoxId = boxes[0].Id },

                // KUT002'ye atanmış ürünler
                new Product { ProductCode = "P003", ProductName = "Klavye", BoxId = boxes[1].Id },
                new Product { ProductCode = "P004", ProductName = "Monitor", BoxId = boxes[1].Id },

                // KUT003'e atanmış ürünler
                new Product { ProductCode = "P005", ProductName = "Kulaklık", BoxId = boxes[2].Id },
                new Product { ProductCode = "P006", ProductName = "Webcam", BoxId = boxes[2].Id },

                // Hiçbir kutuya atanmamış ürünler
                new Product { ProductCode = "P007", ProductName = "USB Hub", BoxId = null },
                new Product { ProductCode = "P008", ProductName = "Mousepad", BoxId = null }
            };

            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
}
