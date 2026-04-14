using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using WarehouseTracker.Data.Context;
using WarehouseTracker.Entities.Models;

namespace WarehouseTracker.Data.Repositories
{
    public class BoxRepository : IBoxRepository
    {
        private readonly AppDbContext _context;

        public BoxRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Box>> GetAllAsync()
        {
            return await _context.Boxes
                .Include(b => b.Products)
                .ToListAsync();
        }

        public async Task<Box?> GetByIdAsync(int id)
        {
            return await _context.Boxes
                .Include(b => b.Products)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task UpdateAsync(Box box)
        {
            _context.Boxes.Update(box);
            await _context.SaveChangesAsync();
        }
    }
}
