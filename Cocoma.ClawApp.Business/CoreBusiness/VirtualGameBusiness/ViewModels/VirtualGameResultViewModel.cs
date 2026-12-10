namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualGameBusiness.ViewModels
{
    public partial class VirtualGameResultViewModel
    {
        public string TaskId { get; set; }
        public int Result { get; set; }
        public string Message { get; set; }

        public VirtualGameResultViewModel()
        {
            Result = 0;
            Message = "再接再厲"; 
        }
    }
}
