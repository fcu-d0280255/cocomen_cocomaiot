namespace Binodata.ClawDevice.Management.Business.CoreBusiness.ManagersBusiness.Models
{
    public partial class AccountModel
    {
        public string UserId { get; set; }
        public string Account { get; set; }
        public string NickName { get; set; }
        public string[] Roles { get; set; }
        public int Layer { get; set; }
        public long ClientId { get; set; }

        public AccountModel()
        {
            Layer = -1;
            ClientId = -1;
        }
    }
}