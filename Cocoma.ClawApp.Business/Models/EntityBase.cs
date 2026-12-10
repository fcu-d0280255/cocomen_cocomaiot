using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Models
{
    public class EntityBase
    {
        public string Id;
        
        public EntityBase()
        {
            this.Id = Guid.NewGuid().ToString();
        }
        public EntityBase(string id)
        {
            this.Id = id;
        }
    }
}
