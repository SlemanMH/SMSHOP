using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSHOP.DAL.Data;
using SMSHOP.DAL.Models;
using SMSHOP.DAL.Repositories.Interfaces;

namespace SMSHOP.DAL.Repositories.Classes
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly ApplicationDbContext _context;
        public OrderItemRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddRangeAsync(List<OrderItem> Item)
        {
            await _context.OrderItems.AddRangeAsync(Item);
            await _context.SaveChangesAsync();
        }
    }
}
