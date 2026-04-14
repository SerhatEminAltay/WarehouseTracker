using System;
using System.Collections.Generic;
using System.Text;

using WarehouseTracker.Entities.Models;

namespace WarehouseTracker.Data.Repositories
{
    public interface IBoxRepository
    {
        Task<IEnumerable<Box>> GetAllAsync();
        Task<Box?> GetByIdAsync(int id);
        Task UpdateAsync(Box box);
    }
}
