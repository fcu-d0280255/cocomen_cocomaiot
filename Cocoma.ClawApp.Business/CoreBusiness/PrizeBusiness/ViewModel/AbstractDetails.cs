namespace Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel
{
    public abstract class AbstractDetails
    {
        public abstract int Inventory { get; set; }
        public abstract int Attribute { get; set; }
        public abstract bool Publish { get; set; }
        public abstract bool IsBig { get; set; }
        public string AttributeName { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public int InventoryName
        {
            get
            {
                return Attribute == 1 ? 9999 : Inventory;
            }
        }

        public string PublishName
        {
            get
            {
                return Publish ? "上架" : "下架";
            }
        }

        public string PrizeClassName
        {
            get
            {
                return IsBig ? "大獎" : "小獎";
            }
        }
    }
}
