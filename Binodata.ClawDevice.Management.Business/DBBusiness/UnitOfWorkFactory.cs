using Binodata.IoT.Cocoma.Entities.EF;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.DBBusiness
{
    public class UnitOfWorkFactory
    {

        /// <summary>
        /// 取得Unit of work
        /// </summary>
        /// <returns></returns>
        //public IUnitOfWork GetUnitOfWork() {

        //    DbContext  dbContext = new BINODATA_IOT_COCOMAEntities();
        //    IUnitOfWork unitOfWork = new EFUnitOfWork(dbContext);

        //    return unitOfWork;
        //}

        public IUnitOfWork GetUnitOfWork<Context>()
            where Context : DbContext, new()
        {
            return new EFUnitOfWork(new Context());
        }
    }
}
