namespace Cocoma.ClawApp.Business.CoreBusiness.BallBusiness.ViewModel
{
    public abstract class AbstractDetails
    {
        public abstract int Value { get; set; }
        public abstract int GameType { get; set; }

        public string GameTypeName
        {
            get
            {
                return GameType == 0 ? "數量" : "機率";
            }
        }

        public string NumberName
        {
            get
            {
                return GameType == 0 ? Value.ToString() : "N/A";
            }
        }


    }
}
