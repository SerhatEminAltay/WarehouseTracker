using System;
using System.Collections.Generic;
using System.Text;

using WarehouseTracker.Entities.Enums;

namespace WarehouseTracker.Entities.Models
{
    public class Box
    {
        public int Id { get; set; }
        public string BoxCode { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public BoxStatus Status { get; set; } = BoxStatus.KoliTamam;

        // Bu kutudaki ürünler
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
