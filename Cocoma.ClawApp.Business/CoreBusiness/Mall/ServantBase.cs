using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.Member.Entities;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mall
{
    public class ServantBase<T> : IDisposable where T : class
    {
        protected static Logger logger = LogManager.GetCurrentClassLogger();
        protected GenericDataAccess<T> dataAccess = null;
        protected IUnitOfWork unitOfWork = null;

        public ServantBase() :
            this(null)
        { }

        public ServantBase(IUnitOfWork unitofWork)
        {
            InitDataAccess(unitofWork);
        }

        private void InitDataAccess(IUnitOfWork unitofWork)
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            this.unitOfWork = unitofWork != null ? unitofWork : factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<T>(this.unitOfWork);
        }

        public virtual void Dispose()
        {
            if (dataAccess != null)
            {
                dataAccess.Dispose();
            }
        }
    }

    public class ServantBase
    {
        protected static Logger logger = LogManager.GetCurrentClassLogger();
        protected IUnitOfWork unitOfWork = null;

        public ServantBase() :
            this(null)
        { }

        public ServantBase(IUnitOfWork unitofWork)
        {
            InitDataAccess(unitofWork);
        }

        private void InitDataAccess(IUnitOfWork unitofWork)
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            this.unitOfWork = unitofWork != null ? unitofWork : factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
        }
    }
}
