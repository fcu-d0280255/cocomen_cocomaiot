using System;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels
{
    public class IndexViewModel
    {
        public long ClientId { get; set; }

        public Guid? ClientGUID { get; set; }
        public string Name { get; set; }
        public string ClientAliasesName { get; set; }
        public string City { get; set; }
        public string Town { get; set; }
        public string LocationAddress { get; set; }
        public string Account { get; set; }
        public Nullable<long> ParentClientId { get; set; }
        public string ParentClientName { get; set; }
        public DateTime? CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public long SystemPoint { get; set; }
        public long PurchasePoint { get; set; }
        public bool HasbeenUsed { get; set; }
        public Nullable<int> ClientStatusId { get; set; }
        public string ClientStatusName { get; set; }
        public string IDN { get; set; }

        public string Creator { get; set; }
    }
}
