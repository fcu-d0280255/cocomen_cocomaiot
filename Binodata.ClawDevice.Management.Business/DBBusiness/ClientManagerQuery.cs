using Binodata.IoT.Cocoma.Entities.EF;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.DBBusiness
{
    public class ClientManagerQuery
    {
        private IGenericRepository<Managers> repo;
        public ClientManagerQuery(IGenericRepository<Managers> repo)
        {
            this.repo = repo;
        }

        public Managers SelectByGUID(Guid guid)
        {
            return repo.FindBy(manager => manager.ManagerGUID == guid).Single();
        }


    }
}
