namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualGameBusiness.ViewModels
{
    public partial class VirtualGameBallWeightViewModel : RandomObject
    {
        public long BallId { get; set; }
        public int BallNumber { get; set; }

        public VirtualGameBallWeightViewModel()
        {
            BallId = 0;
            BallNumber = 0;
        }
    }
}
