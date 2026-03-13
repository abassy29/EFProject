using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Project.Model
{
    public class ProductLine
    {
        public Guid Id { get; set; }
        public string DescInText { get; set; }
        public string DescInHTML { get; set; }
        public string Image { get; set; }

        public virtual ICollection<Product> Products { get; set; } =
         new HashSet<Product>();
    }
}
