using System;
using System.Collections.Generic;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels
{
    public class ClientViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Town { get; set; }
        public string City { get; set; }
        public string LocationAddress { get; set; }
        public Nullable<double> Longitude { get; set; }
        public Nullable<double> Latitude { get; set; }

        public string BusinessHours { get; set; }

        public string Telephone { get; set; }

        public List<string> Type { get; set; }

        public List<string> PicSrc { get; set; }

        public Nullable<int> ClientStatusId { get; set; }
    }
}
