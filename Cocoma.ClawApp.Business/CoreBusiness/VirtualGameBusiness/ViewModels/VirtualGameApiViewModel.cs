namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualGameBusiness.ViewModels
{
    public partial class VirtualGameApiViewModel
    {
        public string TaskId { get; set; }
        public int Currency { get; set; }
        public bool PromoteProb { get; set; }
        public bool Status { get; set; }

        public VirtualGameApiViewModel()
        {
            PromoteProb = false;
        }
    }
}
