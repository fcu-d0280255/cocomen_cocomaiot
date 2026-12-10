using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.AppointedStoreBusiness.ViewModels
{
    public class AppointedStoreDetailViewModel
    {
        public long ClientId { get; set; }
        public Nullable<System.Guid> ClientGUID { get; set; }

        [DisplayName("名稱")]
        public string Name { get; set; }

        [DisplayName("簡稱")]
        public string ClientAliasesName { get; set; }

        [DisplayName("地址")]
        public string City { get; set; }
        public string Town { get; set; }
        public string LocationAddress { get; set; }

        [DisplayName("經度")]
        public Nullable<double> Longitude { get; set; }

        [DisplayName("緯度")]
        public Nullable<double> Latitude { get; set; }

        [DisplayName("次數帳號")]
        public string Account { get; set; }

        [DisplayName("電話")]
        public string Telephone { get; set; }

        [DisplayName("傳真")]
        public string Fax { get; set; }

        [DisplayName("統一編號")]
        public string TaxId { get; set; }

        [DisplayName("營業時間")]
        public string BusinessHours { get; set; }

        [DisplayName("店家資訊")]
        public string Memo { get; set; }

        public Nullable<long> ParentClientId { get; set; }

        [DisplayName("上層單位")]
        public string ParentClientName { get; set; }

        public Nullable<int> ClientStatusId { get; set; }

        [DisplayName("狀態")]
        public string ClientStatusName { get; set; }

        [DisplayName("創建日期")]
        public System.DateTime CreateDateTime { get; set; }

        [DisplayName("更新日期")]
        public Nullable<System.DateTime> UpdateDateTime { get; set; }

        [DisplayName("系統贈送點數")]
        public long SystemPoint { get; set; }

        [DisplayName("購買取得點數")]
        public long PurchasePoint { get; set; }
        public IEnumerable<Photo> Photos { get; set; }

        public List<AppointedStoreDetailManagerViewModel> AppointedStoreDetailManager { get; set; }

        public string Creator { get; set; }


        public AppointedStoreDetailViewModel()
        {
            this.AppointedStoreDetailManager = new List<AppointedStoreDetailManagerViewModel>();
        }
    }
}
