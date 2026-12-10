using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Binodata.Common.WebApi.Models
{
    public class Town
    {
        /// <summary>
        /// City 
        /// </summary>
        public int CityCode { get; set; }

        /// <summary>
        /// Seq
        /// </summary>
        public int TownSequence { get; set; }

        /// <summary>
        /// Zip Code
        /// </summary>
        public string ZipCode { get; set; }

        /// <summary>
        /// Town Name
        /// </summary>
        public string TownName { get; set; }
    }
}