using Binodata.IoT.Cocoma.Entities.EF;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.DBBusiness
{
    public class DeviceQuery
    {
        private IGenericRepository<Devices> repo;
        public DeviceQuery(IGenericRepository<Devices> repo)
        {
            this.repo = repo;
        }

        public Devices SelectByGUID(Guid guid)
        {
            return repo.FindBy(device => device.DeviceGUID == guid).Single();
        }

        public List<Devices> SelectByStore(string account, Guid locationGuid)
        {
            List<Devices> devices = repo.FindBy(device => device.StoreLocations.LocationGUID == locationGuid).ToList();
            List<Devices> filterDevices = devices.Where(device => device.StoreLocations.Managers.Any(x => x.Account == account)).ToList();
            return filterDevices;
        }

    }
}
