using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

using Binodata.IoT.Cocoma.Entities.EF;
using Binodata.Libary.Utility;
using Binodata.MetaTech.Common.Services;
using Binodata.Web.Common.Models;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ManagersBusiness.Models;
using Binodata.ClawDevice.Management.Business.DBBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ConstBusiness;
using Binodata.Web.Common.Constants;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ManagersBusiness.Error;
using Binodata.ClawDevice.Management.Business.CoreBusiness.Services;
using System.Web.Mvc;
using NLog;
using Binodata.IoT.Library.Helper;
using Binodata.IoT.Library.Utility;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.ManagerBusiness
{
    /// <summary>
    /// 
    /// </summary>
    public partial class ManagerServant : IDisposable
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private UserInfo user = null;
        private static string timeZone = null;

        public ManagerServant(UserInfo userInfo)
        {
            user = userInfo;
            timeZone = UserTimeZoneService.GetUserTimeZone(user);
        }


        public static AccountModel GenerateAccount(LoginResult loginResult)
        {
            // 由於sa的Account不存在本地資料庫中,需做特殊處理
            if (loginResult.Roles.Any(role => role == "sa"))
            {
                AccountModel model = MapProperty.Mapping<AccountModel,LoginResult>(loginResult);
                return model;
            }
            else
            {
                AccountModel model = ManagerRecord.First<AccountModel>(m => m.Account == loginResult.Account);
                model.OverrideBy(loginResult);
                return model;
            }
        }
        
        public static IEnumerable<IndexViewModel> IndexBy(string[] Roles)
        {
            return ManagerRecord.Find<IndexViewModel>( m => Roles.Contains(m.Role) );
        }

        public static DetailViewModel Find(Guid guid)
        {
            DetailViewModel vm = ManagerRecord.First<DetailViewModel>(m => m.ManagerGUID == guid);
            if (vm.CreateDateTime != null)
            {
                vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.CreateDateTime.Value, timeZone);
            }
            if (vm.UpdateDateTime != null)
            {
                vm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.UpdateDateTime.Value, timeZone);
            }
            return vm;
        }

        public static DetailViewModel FindByAccount(string account)
        {
            var vm = ManagerRecord.First<DetailViewModel>(m => m.Account == account);
            vm.CreateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.CreateDateTime.Value, timeZone);
            if (vm.UpdateDateTime!=null)
            {
                vm.UpdateDateTime = TimeZoneFactory.GetTimeByZoneInfo(vm.UpdateDateTime.Value, timeZone);
            }
            return vm;
        }

        public static EditViewModel Edit(Guid guid)
        {
            return ManagerRecord.First<EditViewModel>( m => m.ManagerGUID == guid);
        }
        
        public static void Add(string Account, CreateViewModel vo)
        {
            Transaction(() => {

                ManagerRecord.CreateBy<CreateViewModel,Clients>( vo, client => client.Layer == 0, (entity, clients) => 
                {
                    entity.Creator = Account;
                    entity.AccountType = ConstServant.GetAccountTypeByName(vo.Role);
                    if (clients.Any())
                        entity.ClientId = clients.First().ClientId;
                    else
                        throw new Exception("Cilents Table Layer 0 Not Exist");
                } );

                return Register(vo);
            });
        }

        /// <summary>
        /// 驗證ViewModel
        /// </summary>
        /// <param name="mail">信箱</param>
        /// <param name="phone">電話</param>
        /// <returns></returns>
        public static Optional<ModelStateDictionary> CheckViewModel(string mail, string phone)
        {
            return logger.CheckViewModel(modelState =>
            {
                CheckMailPhoneFilled(modelState, mail, phone);
            });
        }

        /// <summary>
        /// 檢查信箱或電話的擇一必填
        /// </summary>
        /// <param name="modelState"></param>
        /// <param name="mail">信箱</param>
        /// <param name="phone">電話</param>
        private static void CheckMailPhoneFilled(ModelStateDictionary modelState, string mail, string phone)
        {
            if (string.IsNullOrEmpty(mail) && string.IsNullOrEmpty(phone))
            {
                modelState.AddModelError("ValidateException", "信箱或電話 擇一必填");
            }
        }

        public static void Update(UpdateViewModel vm)
        {
            ManagerRecord.UpdateFirst( m => m.ManagerGUID == vm.ManagerGUID, vm );
        }

        public static void Delete(Guid guid)
        {
            Transaction( () => {

                var entity = ManagerRecord.DeleteFirst( m => m.ManagerGUID == guid );
                return AuthenticationService.Delete(entity.Account);
            } );
        }

        public static string[] HandleRoles(string loginRole)
        {
            var map = new Dictionary<string, string[]>
            {
                { "sa", new string[] { "管理者" } },
                { "管理者", new string[] { "主機管理者" } }
            };

            return map[loginRole];
        }

        /// <summary>
        /// 驗證總務帳號或下層單位帳號是否重複
        /// </summary>
        /// <param name="account">帳號</param>
        /// <returns></returns>
        public static VOptional<bool> HasAccount(string account)
        {
            bool result = false;
            var query = ManagerRecord.Find<DetailViewModel>(m => m.Account == account);
            var resident = query.SingleOrDefault();
            if (resident == null)
            {
                result = true;
            }
            return VOptional<bool>.Ok(result);
        }

        private static void Transaction<T>( Func<VOptional<T>> func)
        {
            using (TransactionScope scope = new TransactionScope())
            {
                var result = func();
                if (result)
                    scope.Complete();
                else if (result.HasErrorCode())
                    throw new AuthenticationException(result.ErrorMessage, result.ErrorCode);
                else
                    throw new Exception(result.ErrorMessage);
            }
        }

        private static VOptional<RegisterResult> Register(CreateViewModel vo)
        {
            return AuthenticationService.RegisterDirectConfirm(new RegisterModel
            {
                Account = vo.Account,
                Password = vo.Password,
                Email = vo.Mail,
                PhoneNumber = vo.CellPhoneNumber,
                Role = vo.Role,
                NickName = vo.NickName,
                ValidateType = RegisterType.EmailPhoneAtLeastOne
            });
        }

        public void Dispose()
        {
        }
    }


    class ManagerRecord : EntityAccess<BINODATA_IOT_COCOMAEntities, Managers>
    {}
}

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.ManagersBusiness.Models
{
    public partial class AccountModel
    {
        public Clients Clients
        {
            set
            {
                Layer = value.Layer;
                ClientId = value.ClientId;
            } 
        }
    }
}