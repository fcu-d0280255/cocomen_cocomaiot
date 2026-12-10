using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Binodata.Common.WebApi.Models
{
    public class Citycs
    {
        public class City
        {
            /// <summary>
            /// 縣市代碼 
            /// </summary>
            public int CityCode { get; set; }

            /// <summary>
            /// 縣市名稱
            /// </summary>
            public string CityName { get; set; }

        }
    }
}