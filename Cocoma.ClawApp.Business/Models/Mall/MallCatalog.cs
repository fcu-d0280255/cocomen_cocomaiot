using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Models.Mall
{
    public class MallCatalog : Catalog
    {
        public static string Separator = "/";

        private MallCatalog _parent;
        private string _name;
        private string _id_cache;
        private string _name_cache;

        public MallCatalog() : base()
        { }
        public MallCatalog(string id) : base(id)
        { }

        public override Catalog Parent {
            set
            {
                this._parent = (MallCatalog)value;
                this._id_cache = this.GetIdCache();
                this._name_cache = this.GetNameCache();
            }
            get
            {
                return this._parent;
            }
        }
        public override string Name
        {
            set
            {
                this._name = value;
                this._id_cache = this.GetIdCache();
                this._name_cache = this.GetNameCache();
            }
            get
            {
                return this._name;
            }
        }
        public string IdCache
        {
            get
            {
                if (this._id_cache == null)
                    this._id_cache = this.GetIdCache();
                return this._id_cache;
            }
            set { this._id_cache = value; }
        }
        public string NameCache
        {
            get
            {
                if (this._name_cache == null)
                    this._name_cache = this.GetNameCache();
                return this._name_cache;
            }
            set { this._name_cache = value; }
        }

        private string GetIdCache()
        {
            string id_cache;

            id_cache = Separator + this.Id;
            if (this.Parent == null)
                return id_cache;

            return ((MallCatalog)this.Parent).IdCache + id_cache;
        }
        private string GetNameCache()
        {
            string name_cache;

            name_cache = Separator + this.Name;
            if (this.Parent == null)
                return name_cache;

            return ((MallCatalog)this.Parent).NameCache + name_cache;
        }
    }
}
