using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels
{
    public class DetailsViewModel
    {
        public long ClientID { get; set; }
        public string Account { get; set; }
        public string Telephone { get; set; }
        public string Fax { get; set; }
        public Nullable<long> ParentClientId { get; set; }
        public long Amount { get; set; }
        public string ParentClientName { get; set; }
        public Guid? ClientGUID { get; set; }
        public string Name { get; set; }

        [DisplayName("簡稱")]
        public string ClientAliasesName { get; set; }

        public string City { get; set; }
        public string Town { get; set; }
        public string LocationAddress { get; set; }
        public double? Longitude { get; set; }
        public double? Latitude { get; set; }
        public string BusinessHours { get; set; }
        public int Layer { get; set; }
        public DateTime? CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }

        public UserInfo user { get; set; }

        public string Creator { get; set; }
        
        public IEnumerable<ClientManagerViewModel> clientManagerViewModels { get; set; }

        public ClientBankViewModel ClientBankInfo { get; set; }
    }
}
