using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Manufacturer : BaseEntity
    {
        public string Name { get; set; }
        public string Country { get; set; }
        public virtual ICollection<Product> Products { get; } = [];
    }
}
