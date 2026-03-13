using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Project.Model
{
    public class Order_Product
    {
        public Guid Id { get; set; }
       
        public int Qty { get; set; }
        public decimal PriceEach { get; set; }

        public Order Order { get; set; }
        public Guid OrderId { get; set; }

        public Product Product { get; set; }
        public Guid ProductId { get; set; }

    }
}
