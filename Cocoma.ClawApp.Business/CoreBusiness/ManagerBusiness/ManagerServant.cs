using System;
using System.Transactions;
using System.Collections.Generic;
using System.Linq;
using Binodata.Libary.Utility;
using Binodata.MetaTech.Common.Services;
using Binodata.Web.Common.Models;
using Cocoma.ClawApp.Business.DBBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.Service;
using Cocoma.Member.Entities;
using System.Web.Mvc;
using NLog;
using Binodata.Web.Common.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness.Models;
using Binodata.IoT.Library.DBAccess.UnitOfWork;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Binodata.IoT.Library.NetWork.Http;
using System.Web.Configuration;
using Newtonsoft.Json;
using Binodata.IoT.Library.Utility;

namespace Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness
{
    public  class ManagerServant
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private GenericDataAccess<Manager> dataAccess = null;
        private UserInfo user = null;
        private IUnitOfWork unitofWork = null;

        public ManagerServant()
        {
            InitDataAccess();
        }
        public ManagerServant(UserInfo userInfo)
        {
            InitDataAccess();
            user = userInfo;
        }
        private void InitDataAccess()
        {
            UnitOfWorkFactory factory = new UnitOfWorkFactory();
            unitofWork = factory.GetUnitOfWork<COCOMA_MEMBER_DBEntities>();
            dataAccess = new GenericDataAccess<Manager>(unitofWork);
        }

        public static AccountModel GenerateAccount(LoginResult loginResult)
        {
            // 由於sa的Account不存在本地資料庫中,需做特殊處理
            if (loginResult.Roles.Any(role => role == "sa"))
            {
                AccountModel model = MapProperty.Mapping<AccountModel, LoginResult>(loginResult);
                return model;
            }
            else
            {
                AccountModel model = ManagerRecord.First<AccountModel>(m => m.Account == loginResult.Account);
                model.OverrideBy(loginResult);
                return model;
            }
        }

        public VOptional<List<IndexViewModel>> List()
        {
            IQueryable<Manager> query = dataAccess.QueryByCondition(x => x.AccountType == 1 || x.AccountType >= 5).OrderByDescending(x => x.CreateDateTime);

            var vms = AutoMapperInstance.ConvertModel<List<Manager>, List<IndexViewModel>>(query.ToList());

            return VOptional<List<IndexViewModel>>.Ok(vms);

        }

        public List<SelectListItem> GetRoleListData()
        {
            List<SelectListItem> roleList = new List<SelectListItem>();

            roleList.Add(new SelectListItem(){Value = "管理者", Text = "管理者"});
            roleList.Add(new SelectListItem() { Value = "TypeA", Text = "TypeA" });
            roleList.Add(new SelectListItem() { Value = "TypeB", Text = "TypeB" });
            roleList.Add(new SelectListItem() { Value = "TypeC", Text = "TypeC" });
            roleList.Add(new SelectListItem() { Value = "TypeD", Text = "TypeD" });

            return roleList;
        }

        public static DetailsViewModel Details(Guid guid)
        {
            return ManagerRecord.First<DetailsViewModel>(m => m.GUID == guid);
        }

        public static void Add(CreateViewModel vo)
        {
            Transaction(() =>
            {
                ManagerRecord.CreateBy<CreateViewModel, Client>(vo, client => client.Layer == 0, (entity, clients) =>
                {
                    entity.AccountType = GetAccountTypeByName(vo.Role);

                    if (clients.Any())
                        entity.ClientId = clients.First().ClientId;
                    else
                        throw new Exception("Cilents Table Layer 0 Not Exist");
                });
     
                return Register(vo);
            });
        }

      
        public static EditViewModel Edit(Guid guid)
        {
            return ManagerRecord.First<EditViewModel>(m => m.GUID == guid);
        }

        public static EditViewModel Edit(string account)
        {
            return ManagerRecord.First<EditViewModel>(m => m.Account == account);
        }

        public static void Update(Guid guid, UpdateViewModel vm)
        {
            ManagerRecord.UpdateFirst(m => m.GUID == guid, vm);
        }

        public static void ResetPassword(string account, string password)
        {
            Transaction(() =>
           {
               return AuthenticationService.ResetPassword(account, password);
           });
        }

        public static void Delete(Guid guid)
        {
            Transaction(() =>
            {

                var entity = ManagerRecord.DeleteFirst(m => m.GUID == guid);
                return AuthenticationService.Delete(entity.Account);
            });
        }

        private static void Transaction<T>(Func<VOptional<T>> func)
        {
            using (TransactionScope scope = new TransactionScope())
            {
                var result = func();
                if (result)
                    scope.Complete();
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

        public static string[] HandleRoles()
        {
            string[] role = new string[5];
            role[0] = "管理者";
            role[1] = "TypeA";
            role[2] = "TypeB";
            role[3] = "TypeC";
            role[4] = "TypeD";

            return role;
        }

        public static int GetAccountTypeByName(string role)
        {
            return AccountTypeRecord.First<MemberAccountType>(m => m.AccountTypeName == role).AccountTypeId;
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


        public static VOptional<bool> HasAccount(string account)
        {
            bool result = false;
            var query = ManagerRecord.Find<DetailsViewModel>(m => m.Account == account);
            var resident = query.SingleOrDefault();
            if (resident == null)
            {
                result = true;
            }
            return VOptional<bool>.Ok(result);
        }
        
    }
}

namespace Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness.Models
{
    public partial class AccountModel
    {
        public Client Client
        {
            set
            {
                Layer = value.Layer;
                ClientId = value.ClientId;
            }
        }
    }
}
