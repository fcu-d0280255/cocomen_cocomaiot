using Microsoft.VisualStudio.TestTools.UnitTesting;
using ClawAppBusiness.Integration.Test.PreparedData;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.Service;
using Binodata.IoT.Library.CommonModel;

namespace ClawAppBusiness.Integration.Test.CoreBusiness.ManagerBusiness
{
    /// <summary>
    /// Summary description for MemberSetTokenTest
    /// </summary>
    [TestClass]
    public class ManagerServantGetLatLngTest
    {
       
        [TestMethod]
        public void Test_Input_Address_Convert_LatLng()
        {
            var address = "台北市中山區中山北路二段170號";

            string host = "https://maps.googleapis.com/maps/api/geocode/json";
            string key = "AIzaSyCf6Ej5LuFykTEt7MufFfcWtb8S1tjxmLo";


            GeoInformationService geoService = new GeoInformationService(host, key);

            //Optional<string> result = servant.GetLatLng(address);
            LocationInformation result = geoService.GetLocationInfoByAddress(address);

            System.Console.WriteLine(result.Latitude);

            System.Console.WriteLine(result.Longitude);
        }

    }
}
