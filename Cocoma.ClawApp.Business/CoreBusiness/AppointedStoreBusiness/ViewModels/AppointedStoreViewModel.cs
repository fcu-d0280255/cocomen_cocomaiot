using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.AppointedStoreBusiness.ViewModels
{
    public class AppointedStoreViewModel
    {
        public long ClientId { get; set; }
        public Nullable<System.Guid> ClientGUID { get; set; }
        public string TaxId { get; set; }
        public string ClientAliasesName { get; set; }
        public string Telephone { get; set; }
        public string Fax { get; set; }
        public string Name { get; set; }
        public int Layer { get; set; }
        public Nullable<int> ClientType { get; set; }
        public string Town { get; set; }
        public string City { get; set; }
        public string BusinessHours { get; set; }
        public string LocationAddress { get; set; }
        public Nullable<double> Longitude { get; set; }
        public Nullable<double> Latitude { get; set; }
        public string Memo { get; set; }
        public Nullable<long> ParentClientId { get; set; }
        public string ParentClientName { get; set; }
        public string Creator { get; set; }
        public System.DateTime CreateDateTime { get; set; }
        public string Updator { get; set; }
        public Nullable<System.DateTime> UpdateDateTime { get; set; }
        public string Account { get; set; }
        public Nullable<int> ClientStatusId { get; set; }
        public string ClientStatusName { get; set; }
        public long SystemPoint { get; set; }
        public long PurchasePoint { get; set; }
        public bool IsOnSite { get; set; }
        public bool HasBeenUsed { get; set; }
    }
}
