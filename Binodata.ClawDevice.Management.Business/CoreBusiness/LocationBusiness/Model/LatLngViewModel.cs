using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.LocationBusiness.Model
{
    public class LatLngViewModel
    {
        [JsonProperty("results")]
        public List<GoogleMapApiResult> Results { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        public LatLngViewModel()
        {
            Results = new List<GoogleMapApiResult>();
        }
    }


    public class Location
    {
        [JsonProperty("lat")]
        public double LocationLat { get; set; }
        [JsonProperty("lng")]
        public double LocationLng { get; set; }
    }

    public class Northeast
    {
        [JsonProperty("lat")]
        public double NortheastLat { get; set; }
        [JsonProperty("lng")]
        public double NortheastLng { get; set; }
    }

    public class Southwest
    {
        [JsonProperty("lat")]
        public double SouthwestLat { get; set; }
        [JsonProperty("lng")]
        public double SouthwestLng { get; set; }
    }

    public class Viewport
    {
        [JsonProperty("northeast")]
        public Northeast Northeast { get; set; }
        [JsonProperty("southwest")]
        public Southwest Southwest { get; set; }
    }

    public class Geometry
    {
        [JsonProperty("location")]
        public Location Location { get; set; }
        
        [JsonProperty("location_type")]
        public string LocationType { get; set; }
        
        [JsonProperty("viewport")]
        public Viewport ViewPort { get; set; }
    }

    public class GoogleMapApiResult
    {
        [JsonProperty("address_components")]
        public List<AddressComponent> AddressComponents { get; set; }

        [JsonProperty("formatted_address")]
        public string FormattedAddress { get; set; }

        [JsonProperty("geometry")]
        public Geometry Geometry { get; set; }

        [JsonProperty("place_id")]
        public string PlaceId { get; set; }


        [JsonProperty("types")]
        public List<string> Types { get; set; }
    }


    public class AddressComponent
    {
        [JsonProperty("long_name")]
        public string LongName { get; set; }

        [JsonProperty("short_name")]
        public string ShortName { get; set; }

        [JsonProperty("types")]
        public List<string> Types { get; set; }
    }

}
