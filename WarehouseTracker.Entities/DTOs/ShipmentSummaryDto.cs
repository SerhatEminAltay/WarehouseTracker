using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseTracker.Entities.DTOs
{
    public class ShipmentSummaryDto
    {
        public int KoliTamam { get; set; }
        public int KoliHazir { get; set; }
        public int KoliSevkEdilmis { get; set; }
    }
}
