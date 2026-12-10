using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using Cocoma.ClawApp.Business.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels
{
    /// <summary>
    /// 
    /// </summary>
    public class ClientSettingViewModel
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
        public string Creator { get; set; }
        public System.DateTime CreateDateTime { get; set; }
        public string Updator { get; set; }
        public Nullable<System.DateTime> UpdateDateTime { get; set; }
        public ManagerBusiness.ViewModels.DetailsViewModel DetailsViewModel { get; set; }
        public int SystemPoint { get; set; }

        public int PurchasePoint { get; set; }

        public string CategoryName { get; set; }
        public IEnumerable<Photo> Photos { get; set; }

        public string Email { get; set; }
        public string FinancialCode { get; set; }
        public string BankAccount { get; set; }

        public ClientSharedRewardInfoViewModel sharedRewardInfo { get; set; }

        public string UpdateTimeString
        {
            get
            {
                return UpdateDateTime != null ? UpdateDateTime.Value.ToString("yyyy/MM/dd HH:mm:ss") : "";
            }
        }

        public string Account { get; set; }
        public Nullable<int> ClientStatusId { get; set; }

        public string ParentClientName { get; set; }

        public string ClientStatusText
        {
            get
            {
                return ClientStatusId != null ?
                       GeneralConstType.GetClientStatusName(ClientStatusId.Value)
                      : string.Empty;

            }
        }

        public string ClientTypeText
        {

            get
            {
                return ClientType != null ?
                       GeneralConstType.GetClientTypeName(ClientType.Value)
                      : string.Empty;

            }

        }

        public string EncryptionGuid
        {
            get {
                SymmetricEncryption encryptService = new SymmetricEncryption();
                return encryptService.Encrypt(ClientGUID.ToString());
            }
        }


        public ClientSettingViewModel()
        {
            this.DetailsViewModel = new ManagerBusiness.ViewModels.DetailsViewModel();
        }
    }
}
