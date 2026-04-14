using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseTracker.Entities.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;

        // Hangi kutuda olduğu, atanmamışsa null
        public int? BoxId { get; set; }
        public Box? Box { get; set; }
    }
}
