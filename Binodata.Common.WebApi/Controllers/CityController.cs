using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static Binodata.Common.WebApi.Models.Citycs;

namespace Binodata.Common.WebApi.Controllers
{
    public class CityController : ApiController
    {

        City[] result = new City[]{
            new City(){CityCode=1,CityName="臺北市"},
            new City(){CityCode=2,CityName="基隆市"},
            new City(){CityCode=3,CityName="新北市"},
            new City(){CityCode=4,CityName="宜蘭縣"},
            new City(){CityCode=5,CityName="新竹市"},
            new City(){CityCode=6,CityName="新竹縣"},
            new City(){CityCode=7,CityName="桃園市"},
            new City(){CityCode=8,CityName="苗栗縣"},
            new City(){CityCode=9,CityName="臺中市"},
            new City(){CityCode=11,CityName="彰化縣"},
            new City(){CityCode=12,CityName="南投縣"},
            new City(){CityCode=13,CityName="嘉義市"},
            new City(){CityCode=14,CityName="嘉義縣"},
            new City(){CityCode=15,CityName="雲林縣"},
            new City(){CityCode=16,CityName="臺南市"},
            new City(){CityCode=18,CityName="高雄市"},
            new City(){CityCode=20,CityName="澎湖縣"},
            new City(){CityCode=21,CityName="屏東縣"},
            new City(){CityCode=22,CityName="臺東縣"},
            new City(){CityCode=23,CityName="花蓮縣"},
            new City(){CityCode=24,CityName="金門縣"},
            new City(){CityCode=25,CityName="連江縣"},
        };
            

        // GET api/<controller>
        public IHttpActionResult Get()
        {
            return Ok<IEnumerable<City>>(result);
        }
        
    }
}