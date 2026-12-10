using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Models
{
    public class PrizePhoto : Photo
    {
        public string Folder { get { return "Prize"; } }
        public string PrizeId { get; set; }
        public string Url { get; set; }
    }
}
