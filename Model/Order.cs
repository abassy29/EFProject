using System;
using System.Collections.Generic;

namespace EF_Project.Model
{
    public class Order
    {
        public Guid Id { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime RequiredDate { get; set; }
        public DateTime ShippedDate { get; set; }
        public int Status { get; set; }
        public string Comments { get; set; }

        // nav props
        public Customer Customer { get; set; }
        public Guid CustomerId { get; set; }

        public virtual ICollection<Order_Product> Order_Products { get; set; } =new HashSet<Order_Product>();
    }
}
