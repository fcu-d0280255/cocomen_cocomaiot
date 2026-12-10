using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels
{
    public class ClientListViewModel
    {
        public string Name { get; set; }
        public string Telephone { get; set; }
        public string Town { get; set; }
        public string City { get; set; }
        public string LocationAddress { get; set; }
        public string BusinessHours { get; set; }
        public float Longitude { get; set; }
        public float Latitude { get; set; }
        public string Email { get; set; }
        public string Memo { get; set; }
        public List<string> PicUrl { get; set; }
    }
}
