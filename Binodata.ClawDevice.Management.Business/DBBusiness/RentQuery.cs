using Binodata.IoT.Cocoma.Entities.EF;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.DBBusiness
{
    public class RentQuery
    {
        private IGenericRepository<ClientRentSetting> repo;
        public RentQuery(IGenericRepository<ClientRentSetting> repo) 
        {
            this.repo = repo;
        }

        public ClientRentSetting SelectByGUID(Guid clientGuid)
        {
            return repo.FindBy(x => x.Clients.ClientGUID == clientGuid).Single();
        }
        
    }
}
