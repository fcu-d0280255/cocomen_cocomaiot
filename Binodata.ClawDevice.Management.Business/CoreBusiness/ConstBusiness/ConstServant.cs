using Binodata.ClawDevice.Management.Business.DBBusiness;
using Binodata.IoT.Cocoma.Entities.EF;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.ConstBusiness
{
    /// <summary>
    /// 
    /// </summary>
    public class ConstServant
    {
        private static List<AccountType> AccountTypes = new List<AccountType>();

        private static List<DeviceType> DeviceTypes = new List<DeviceType>();

        private static List<UseStatusType> UseStatusTypes = new List<UseStatusType>();


        private static IUnitOfWork GetUnitOfWork()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            IUnitOfWork unitofWork = factory.GetUnitOfWork<BINODATA_IOT_COCOMAEntities>();
            return unitofWork;
        }

        private static void InitAccountType()
        {
            if (AccountTypes.Count == 0)
            {
                lock (AccountTypes)
                {
                    if (AccountTypes.Count == 0)
                    {
                        using (GenericDataAccess<AccountType> dataAccess = new GenericDataAccess<AccountType>(GetUnitOfWork()))
                        {
                            AccountTypes = dataAccess.QueryByCondition(x => true).ToList();
                        }
                    }
                }
            }

        }

        private static void InitDeviceType()
        {
            if (DeviceTypes.Count == 0)
            {
                lock (DeviceTypes)
                {
                    if (DeviceTypes.Count == 0)
                    {
                        using (GenericDataAccess<DeviceType> dataAccess = new GenericDataAccess<DeviceType>(GetUnitOfWork()))
                        {
                            DeviceTypes = dataAccess.QueryByCondition(x => true).ToList();
                        }
                    }
                }
            }

        }

        private static void InitUseStatusType()
        {
            if (UseStatusTypes.Count == 0)
            {
                lock (UseStatusTypes)
                {
                    if (UseStatusTypes.Count == 0)
                    {
                        using (GenericDataAccess<UseStatusType> dataAccess = new GenericDataAccess<UseStatusType>(GetUnitOfWork()))
                        {
                            UseStatusTypes = dataAccess.QueryByCondition(x => true).ToList();
                        }
                    }
                }
            }

        }

        public static int GetAccountTypeByName(string role)
        {
            InitAccountType();

            return AccountTypes.Where(x => x.AccountTypeName == role).Single().AccountTypeId;
        }

        public static string GetAccountTypeName(int id)
        {
            InitAccountType();
            return AccountTypes.Where(x => x.AccountTypeId == id).Single().AccountTypeName;
        }

        public static string GetDeviceTypeName(int id)
        {
            InitDeviceType();
            return DeviceTypes.Where(x => x.DeviceIdType == id).Single().DeviceTypeName;
        }

        public static string GetUseStatusName(int? id)
        {
            InitUseStatusType();
            if (id == null)
            {
                return "未知";
            }
            return UseStatusTypes.Where(x => x.UseStatusId == id).Single().UseStatusDescription;
        }

        /// <summary>
        /// 取得Account Type List
        /// </summary>
        /// <returns></returns>
        public static List<AccountType> GetAccountType()
        {
            InitAccountType();

            return AccountTypes;
        }

        /// <summary>
        /// 取得 Device Type List
        /// </summary>
        /// <returns></returns>
        public static List<DeviceType> GetDeviceType()
        {
            InitDeviceType();
            return DeviceTypes;
        }

        /// <summary>
        /// 取得 Use status type List
        /// </summary>
        /// <returns></returns>
        public static List<UseStatusType> GetUseStatusType()
        {
            InitUseStatusType();
            return UseStatusTypes;
        }

        public static string GetActiveStatusText(bool isActive)
        {

            if (isActive)
            {
                return "開通";
            }
            return "未開通";
        }
    }

    public static class DeviceTypeCode
    {
        public const int Non = 0;
        public const int Special = 1;
        public const int General = 2;
        public const int Coin = 3;
    }
}
