using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Project.Model
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Scale { get; set; }
        public string Vendor { get; set; }
        public string PdtDescription { get; set; }
        public int QtyInStock { get; set; }
        public decimal BuyPrice { get; set; }
        public string MSRP { get; set; }
        public virtual ICollection<Order_Product> Order_Products { get; set; } =new HashSet<Order_Product>();

        public ProductLine ProductLine { get; set; }
        public Guid ProductLineId { get; set; }

    }
}
