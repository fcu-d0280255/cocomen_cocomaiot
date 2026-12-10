using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness.ViewModel
{
    public class GetVIPListViewModel
    {
        public List<DateStatusList> DateStatusList { get; set; }
        public Guid ProductId { get; set; }
        public string StoreProductId { get; set; }
        public Guid TaskGuid { get; set; }
        public int Deposit { get; set; }
        public int MemberDeposit { get; set; }
        public int Level { get; set; }
        public bool IsFirst { get; set; }
        public DateTime CreateDateTime { get; set; }
        public string CreateDateTimeString {
            get {
                return this.CreateDateTime.ToString("yyyyMMdd");
            }
        }

    }

    public class DateStatusList
    {
        public DateTime AvailableDateTime { get; set; }
        public DateTime UpdateDateTime { get; set; }
        public bool Status { get; set; }
        public bool MackUpStatus { get; set; }
        public int Order { get; set; }
        public string AvailableDateTimeString {
            get {
                return this.AvailableDateTime.ToString("yyyyMMdd");
            }
        }
        public string UpdateDateTimeString {
            get {
                return this.UpdateDateTime.ToString("yyyyMMdd");
            }
        }
    }
}
