using Binodata.IoT.Cocoma.Entities.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeviceManagementBusiness.Integration.Test.PreparedData
{
    public class TestNewsPrepareData
    {
        public static Guid LocationGUID = Guid.Parse("C3040788-3DDF-4CD5-8F2E-746569873BF6");
        public static string LocationCode = "測試店";
        public static bool IsBinding = false;
        public static string Creator = "test";

        public static StoreLocations GetTestManagerData()
        {
            StoreLocations storeLocations = new StoreLocations();
            storeLocations.LocationGUID = LocationGUID;
            storeLocations.LocationCode = LocationCode;
            storeLocations.IsBinding = IsBinding;
            storeLocations.Creator = Creator;
            return storeLocations;
        }
    }
}
