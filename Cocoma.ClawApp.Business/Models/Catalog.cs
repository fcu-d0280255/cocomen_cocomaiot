using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Models
{
    public class Catalog : EntityBase
    {
        public Catalog() : base()
        { }
        public Catalog(string id) : base(id)
        { }

        public virtual Catalog Parent { get; set; }
        public virtual string Name { get; set; }
        public virtual List<Catalog> Children { get; set; }
        public bool IsLast { get; set; }
    }
}
