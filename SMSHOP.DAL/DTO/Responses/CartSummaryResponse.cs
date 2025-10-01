using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSHOP.DAL.DTO.Responses
{
    public class CartSummaryResponse
    {
        public List<CartResponse> Items { get; set; } = new List<CartResponse>();
        public decimal CartTotal => Items.Sum(i => i.TotalPrice);
    }
}
