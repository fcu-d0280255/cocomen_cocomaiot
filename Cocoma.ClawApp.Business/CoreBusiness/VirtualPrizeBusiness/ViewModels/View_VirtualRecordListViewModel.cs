using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.ViewModels.Mall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualPrizeBusiness.ViewModels
{
    public class View_VirtualRecordListViewModel
    {
        public long Id { get; set; }
        public Guid GUID { get; set; }
        public string Account { get; set; }
        public Guid MemberGuid { get; set; }
        public string PrizeTitle { get; set; }
        public string PrizeName { get; set; }
        public string PrizeType { get; set; }
        public DateTime? CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public DateTime? DueDateTime { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string ContactAddress { get; set; }
        public string PostalCode { get; set; }
        public int Type { get; set; }
        public int Status { get; set; }
        public int? InnerStatus { get; set; }
        public int GetSource { get; set; }
        public string TypeName { get; set; }
        public string StatusName { get; set; }
        public string ClientName { get; set; }

        public string InnerStatusName { get {
                return EnumExtenstions.ToDescription((InnerExchangeStatusEnum)Enum.Parse(typeof(InnerExchangeStatusEnum), this.InnerStatus.ToString()));
            }
        }

        public string TurnContactPhone {
            get {
                if (ContactPhone == null)
                    return ContactPhone;

                var count = ContactPhone.Count();
                if(count == 10 && ContactPhone[1] == '9')
                {
                    return ContactPhone.Insert(4, "-");
                }
                else if(count == 8 && ContactPhone[2] != '-')
                {
                    return ContactPhone.Insert(2, "-");
                }
                else
                {
                    return ContactPhone;
                }
            }
        }

        public bool IsSpecialCountry {
            get {
                if (ContactAddress == null || ContactAddress == "")
                    return false;
                else
                {
                    char element = ContactAddress[0];
                    if( element == '金' || element == '連' || element == '澎')
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }
    }

}
