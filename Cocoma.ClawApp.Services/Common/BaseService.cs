using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cocoma.Member.Entities;
using Binodata.IoT.Cocoma.Entities.EF;

namespace Cocoma.ClawApp.Services.Common
{
    /// <summary>
    /// base service
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class BaseService<T> : IDisposable
        where T : class
    {
        /// <summary>
        /// COCOMA_MEMBER_DB:dbModel
        /// </summary>
        protected COCOMA_MEMBER_DBEntities DbModel { get; set; }

        /// <summary>
        /// BINODATA_IOT_COCOMAEntities:店家
        /// </summary>
        protected BINODATA_IOT_COCOMAEntities IotDbModel { get; set; }

        /// <summary>
        /// BaseService建構子 
        /// </summary>
        /// <param name="dbModel">dbModel</param>
        protected BaseService(COCOMA_MEMBER_DBEntities dbModel)
        {
            DbModel = dbModel;
        }

        /// <summary>
        /// BaseService建構子 
        /// </summary>
        /// <param name="dbModel">dbModel</param>
        /// <param name="iotDbModel"></param>
        protected BaseService(COCOMA_MEMBER_DBEntities dbModel, BINODATA_IOT_COCOMAEntities iotDbModel)
        {
            DbModel = dbModel;
            IotDbModel = iotDbModel;
        }

        /// <summary>
        /// Dispose
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Dispose
        /// </summary>
        /// <param name="disposing">true:釋放；false:不釋放</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!disposing || DbModel == null)
            {
                return;
            }

            DbModel.Dispose();
            DbModel = null;
        }
    }
}
