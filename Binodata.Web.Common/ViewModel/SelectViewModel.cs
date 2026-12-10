using System.Collections.Generic;

namespace Binodata.Web.Common.ViewModel
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class SelectOneOrZero
    {
        public SelectOneOrZero()
        {
            SelectSet = new List<Item>();
        }
        public int? Id { get; set; }
        public List<Item> SelectSet { get; set; }
    }

    public class SelectOnlyOne
    {
        public SelectOnlyOne()
        {
            SelectSet = new List<Item>();
        }
        public int Id { get; set; }
        public List<Item> SelectSet { get; set; }
    }

    public class SelectOneOrMany
    {
        public SelectOneOrMany()
        {
            IdList = new List<int>();
            SelectSet = new List<Item>();
        }

        public List<int> IdList { get; set; }
        public List<Item> SelectSet { get; set; }
    }

    public class SelectZeroOrMany
    {
        public SelectZeroOrMany()
        {
            IdList = new List<int>();
            SelectSet = new List<Item>();
        }

        public List<int> IdList { get; set; }
        public List<Item> SelectSet { get; set; }
    }

    public class Toggle
    {
        public Toggle()
        {
            ON = "on";
            OFF = "off";
        }

        public bool Value { get; set; }
        public string ON { get; set; }
        public string OFF { get; set; }
    }
}