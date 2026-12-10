using Cocoma.Member.Entities;
using System;
using System.Collections.Generic;

namespace Cocoma.ClawApp.Business.CoreBusiness.HomeBusiness.ViewModels
{
    public class IndexViewModel
    {
        public IndexViewModel()
        {
            ClientPoc = new List<ClientPoc>();
            ClientPocLog = new List<ClientPocLog>();
        }
        public long ClientId { get; set; }
        public Nullable<System.Guid> ClientGUID { get; set; }
        public string TaxId { get; set; }
        public string ClientAliasesName { get; set; }
        public string Name { get; set; }
        public int Layer { get; set; }
        public Nullable<int> ClientType { get; set; }
        public Nullable<long> ParentClientId { get; set; }

        public List<ClientPocLog> ClientPocLog { get; set; }

        public List<ClientPoc> ClientPoc { get; set; }

        public long PocketAmountSum { get; set; }
        public string Account { get; set; }

        public string ValidateError { get; set; }

        //public List<DepositQRCodeListViewModel> depositQRCodeListViewModel { get; set; }

        //public List<DepositQRCodeListViewModel> depositCoinQRCodeListViewModel { get; set; }
        public List<DepositQRCodeGroupViewModel> DepositQRCodeGroupViewModel { get; set; }
        public List<DepositQRCodeGroupViewModel> CoinQRCodeGroupViewModel { get; set; }

        public int AccountType { get; set; }
    }
}
