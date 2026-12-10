using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualPrizeBusiness.ViewModels
{
    public class PickUpSelfListViewModel
    {
        public long Id { get; set; }
        public Guid GUID { get; set; }
        public string MemberName { get; set; }
        public string Account { get; set; }
        public Guid MemberGuid { get; set; }
        public string PrizeTitle { get; set; }
        public string PrizeName { get; set; }
        public string PrizeType { get; set; }
        public DateTime? CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public DateTime? DueDateTime { get; set; }
        public int? Type { get; set; }
        public int? Status { get; set; }
        public int? InnerStatus { get; set; }
        public int? GetSource { get; set; }
        public string TypeName { get; set; }
        public string StatusName { get; set; }
        public string InnerStatusName {
            get {
                switch (InnerStatus)
                {
                    case 0 :
                        return "未審核";
                    case 1 :
                        return "已審核";
                    default :
                        return "";
                }
            }
        }
        public string ClientName { get; set; }
        public string ManagerName { get; set; }
        
    }
}
