using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseTracker.Entities.DTOs
{
    public class BoxDto
    {
        public int Id { get; set; }
        public string BoxCode { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public List<ProductDto> Products { get; set; } = new();
    }
}
