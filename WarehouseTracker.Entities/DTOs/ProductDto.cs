using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseTracker.Entities.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int? BoxId { get; set; }
        public string? BoxCode { get; set; }
    }
}
