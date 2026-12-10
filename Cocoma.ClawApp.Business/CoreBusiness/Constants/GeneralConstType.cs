using Cocoma.ClawApp.Business.CoreBusiness.Exceptions;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.Member.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Constants
{
    public class GeneralConstType
    {

        private static List<MemberAccountType> AccountTypeList = new List<MemberAccountType>();

        private static List<ClientType> ClientTypeList = new List<ClientType>();

        private static List<ClientStatus> ClientStatusList = new List<ClientStatus>();

        private static List<Currency> CurrencyTypeList = new List<Currency>();

        private static List<APPStatus> APPStatusTypeList = new List<APPStatus>();

        private static List<IniTable> IniTableList = new List<IniTable>();

        private static List<Prize> PrizeList = new List<Prize>();

        private static List<BallPrizeType> BallPrizeTypeList = new List<BallPrizeType>();

        private static List<ApiTable> ExceptionTypeList = new List<ApiTable>();

        private static List<GameStatus> GameStatusList = new List<GameStatus>();

        private static List<LotteryStatus> LotteryStatusList = new List<LotteryStatus>();

        private static List<DepositType> DepositTypeList = new List<DepositType>();

        private static List<PaymentType> PaymentTypeList = new List<PaymentType>();


        /// <summary>
        /// get account type code by name
        /// </summary>
        /// <param name="typeName"></param>
        /// <returns></returns>
        public static int GetAccountTypeCode(string typeName)
        {
            if (AccountTypeList.Count == 0)
            {
                lock (AccountTypeList) {
                    LoadAccountType();
                }
            }
            return AccountTypeList.Where(x => x.AccountTypeName == typeName).Single().AccountTypeId;
        }

        /// <summary>
        /// get account type by name
        /// </summary>
        /// <param name="typeId"></param>
        /// <returns></returns>
        public static string GetAccountTypeName(int typeId) {

            if (AccountTypeList.Count == 0)
            {
                lock (AccountTypeList)
                {
                    LoadAccountType();
                }
            }
            return AccountTypeList.Where(x => x.AccountTypeId == typeId).Single().AccountTypeName;
        }

        private static void LoadAccountType()
        {
             AccountTypeList = AccountTypeRecord.FindAll<MemberAccountType>();
        }


        /// <summary>
        /// get Client type code by name
        /// </summary>
        /// <param name="typeName"></param>
        /// <returns></returns>
        public static int GetClientTypeCode(string typeName)
        {
            if (ClientTypeList.Count == 0)
            {
                lock (ClientTypeList)
                {
                    LoadClientType();
                }
            }
            return ClientTypeList.Where(x => x.TypeName == typeName).Single().Id;
        }

        /// <summary>
        /// get Client type by name
        /// </summary>
        /// <param name="typeId"></param>
        /// <returns></returns>
        public static string GetClientTypeName(int typeId)
        {
            if (ClientTypeList.Count == 0)
            {
                lock (ClientTypeList)
                {
                    LoadClientType();
                }
            }
            return ClientTypeList.Where(x => x.Id == typeId).Single().TypeName;
        }


        private static void LoadClientType()
        {
            ClientTypeList = ClientTypeRecord.FindAll<ClientType>();
        }

        public static int GetClientStatusCode(string name) {

            if (ClientStatusList.Count == 0)
            {
                lock (ClientStatusList)
                {
                    LoadClientStatus();
                }
            }
            return ClientStatusList.Where(x => x.TypeName == name).Single().ClientStatusId;

        }

        public static string GetClientStatusName(int id) {
            if (ClientStatusList.Count == 0)
            {
                lock (ClientStatusList)
                {
                    LoadClientStatus();
                }
            }
            return ClientStatusList.Where(x => x.ClientStatusId == id).Single().TypeName;
        }

        private static void LoadClientStatus()
        {
             ClientStatusList = ClientStatusRecord.FindAll<ClientStatus>();
        }




        public static int GetCurrencyTypeCode(string name)
        {

            if (CurrencyTypeList.Count == 0)
            {
                lock (CurrencyTypeList)
                {
                    LoadCurrencyType();
                }
            }
            return CurrencyTypeList.Where(x => x.Type == name).Single().CurrencyId;

        }

        public static string GetCurrencyTypeName(int id)
        {
            if (CurrencyTypeList.Count == 0)
            {
                lock (CurrencyTypeList)
                {
                    LoadCurrencyType();
                }
            }
            return CurrencyTypeList.Where(x => x.CurrencyId == id).Single().Type;
        }

        private static void LoadCurrencyType()
        {
            CurrencyTypeList = CurrencyRecord.FindAll<Currency>();
        }





        public static int GetAPPStatusTypeCode(string name)
        {

            if (APPStatusTypeList.Count == 0)
            {
                lock (APPStatusTypeList)
                {
                    LoadAPPStatusType();
                }
            }
            return APPStatusTypeList.Where(x => x.TypeName == name).Single().Id;

        }

        public static string GetAPPStatusTypeName(int id)
        {
            if (APPStatusTypeList.Count == 0)
            {
                lock (APPStatusTypeList)
                {
                    LoadAPPStatusType();
                }
            }
            return APPStatusTypeList.Where(x => x.Id == id).Single().TypeName;
        }

        private static void LoadAPPStatusType()
        {
            APPStatusTypeList = APPStatusRecord.FindAll<APPStatus>();
        }


        public static int GetIniTableAmount(string memo)
        {
            if (IniTableList.Count == 0)
            {
                lock (IniTableList)
                {
                    LoadIniTable();
                }
            }
            return IniTableList.Where(x => x.Memo == memo).Single().Amount;
        }
        private static void LoadIniTable()
        {
            IniTableList = initableRecord.FindAll<IniTable>();
        }


        public static long GetPrizeId(string Title)
        {
            if (PrizeList.Count == 0)
            {
                lock (PrizeList)
                {
                    LoadPrizeTable();
                }
            }
            return PrizeList.Where(x => x.Title == Title).Single().Id;
        }
        private static void LoadPrizeTable()
        {
            PrizeList = PrizeRecord.FindAll<Prize>();
        }

        public static int GetBallPrizeTypeId(string name)
        {
            if (BallPrizeTypeList.Count == 0)
            {
                lock (BallPrizeTypeList)
                {
                    LoadBallPrizeTypeTable();
                }
            }
            return BallPrizeTypeList.Where(x => x.Name == name).Single().Id;
        }

        public static string GetBallPrizeTypeName(int id)
        {
            if (BallPrizeTypeList.Count == 0)
            {
                lock (BallPrizeTypeList)
                {
                    LoadBallPrizeTypeTable();
                }
            }
            return BallPrizeTypeList.Where(x => x.Id == id).Single().Name;
        }

        private static void LoadBallPrizeTypeTable()
        {
            BallPrizeTypeList = BallPrizeTypeRecord.FindAll<BallPrizeType>();
        }

        /// <summary>
        /// get exception result message by resultcode
        /// </summary>
        /// <param name="resultCode"></param>
        /// <returns></returns>
        public static string GetExceptionResultMessage(string resultCode)
        {
            if (ExceptionTypeList.Count == 0)
            {
                lock (ExceptionTypeList)
                {
                    LoadExceptionType();
                }
            }
            return ExceptionTypeList.Where(x => x.ResultCode == resultCode).Single().ResultMessage;
        }

        private static void LoadExceptionType()
        {
            ExceptionTypeList = ApiExceptionRecord.FindAll<ApiTable>();
        }


        public static int GetGameStatusId(string name)
        {
            if (GameStatusList.Count == 0)
            {
                lock (GameStatusList)
                {
                    LoadGetGameStatus();
                }
            }
            return GameStatusList.Where(x => x.Name == name).Single().Id;
        }

        public static string GetGameStatusName(int Id)
        {
            if (GameStatusList.Count == 0)
            {
                lock (GameStatusList)
                {
                    LoadGetGameStatus();
                }
            }
            return GameStatusList.Where(x => x.Id == Id).Single().Name;
        }


        private static void LoadGetGameStatus()
        {
            GameStatusList = GameStatusRecord.FindAll<GameStatus>();
        }

        public static int GetLotteryStatusId(string TypeName)
        {
            if (LotteryStatusList.Count == 0)
            {
                lock (LotteryStatusList)
                {
                    LoadLotteryStatus();
                }
            }
            return LotteryStatusList.Where(x => x.TypeName == TypeName).Single().Id;
        }


        private static void LoadLotteryStatus()
        {
            LotteryStatusList = LotteryStatusRecord.FindAll<LotteryStatus>();
        }


        public static int GetDepositTypeId(string TypeName)
        {
            if (DepositTypeList.Count == 0)
            {
                lock (DepositTypeList)
                {
                    LoadDepositType();
                }
            }
            return DepositTypeList.Where(x => x.Name == TypeName).Single().Id;
        }


        private static void LoadDepositType()
        {
            DepositTypeList = DepositTypeRecord.FindAll<DepositType>();
        }

        public static int GetPaymentTypeListId(string spGatwayCode)
        {
            if (PaymentTypeList.Count == 0)
            {
                lock (PaymentTypeList)
                {
                    LoadPaymentType();
                }
            }
            return PaymentTypeList.Where(x => x.SpGatwayCode == spGatwayCode).Single().Id;
        }


        private static void LoadPaymentType()
        {
            PaymentTypeList = PaymentTypeRecord.FindAll<PaymentType>();
        }
        
    }
}
