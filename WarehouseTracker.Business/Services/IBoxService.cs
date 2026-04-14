using System;
using System.Collections.Generic;
using System.Text;
using WarehouseTracker.Entities.DTOs;

namespace WarehouseTracker.Business.Services
{
    public interface IBoxService
    {
        Task<IEnumerable<BoxDto>> GetAllBoxesAsync();
        Task AssignProductToBoxAsync(int boxId, int productId);
        Task UpdateBoxStatusAsync(int boxId, int status);
        Task<ShipmentSummaryDto> GetShipmentSummaryAsync();
    }
}
