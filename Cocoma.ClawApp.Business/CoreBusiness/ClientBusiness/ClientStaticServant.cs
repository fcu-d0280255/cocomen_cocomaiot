using System;
using System.Linq;
using System.Collections.Generic;
using Binodata.IoT.Library.DataResult;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.Business.DBBusiness;
using Binodata.IoT.Library.Utility;
using Cocoma.Member.Entities;
using Cocoma.ClawApp.Business.ViewModels;
using System.Web.Mvc;
using Binodata.IoT.Library.Helper;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness
{
    public static class ClientStaticServant
    {
        public static IEnumerable<IndexViewModel> Index()
        {
            return ClientRecord.FindAll<IndexViewModel>();
        }

        public static ApiResult<List<CooperationSiteViewModel>> IndexForApi()
        {
            try
            {
                var result = from model in ClientRecord.FindAll<CooperationSite>()
                             select new CooperationSiteViewModel
                             {
                                 Name = model.Name,
                                 City = model.City,
                                 Town = model.Town,
                                 Address = model.LocationAddress,
                                 Longitude = model.Longitude,
                                 Latitude = model.Latitude,
                                 BusinessHours = model.BusinessHours,
                                 Memo = model.Memo,
                                 CreateDateTime = model.CreateDateTime.Regular(),
                                 UpdateDateTime = model.UpdateDateTime.Regular()
                             };
                return Api.OK(result.ToList());
            }
            catch
            {
                return Api.Error<List<CooperationSiteViewModel>>("其他錯誤( 199 )");
            }
        }

        public static DetailsViewModel Details(Guid guid)
        {
            return ClientRecord.First<DetailsViewModel>(m => m.ClientGUID == guid);
        }

        public static UpdateViewModel Edit(Guid guid)
        {
            return ClientRecord.First<UpdateViewModel>(m => m.ClientGUID == guid);
        }

        public static void Update(Guid clientGUID, UpdateViewModel vm)
        {
            ClientRecord.UpdateFirst(m => m.ClientGUID == clientGUID, vm);
        }

        public static void Create(CreateViewModel vm)
        {
            ClientRecord.Create(vm);

        }

        public static void Delete(Guid guid)
        {
            ClientRecord.DeleteFirst(m => m.ClientGUID == guid);
        }

        private static string Regular(this DateTime? time)
        {
            return time.HasValue ? time.Value.ToString("yyyyMMddHHmmss") : null;
        }

        public static string GenerateClientAccount()
        {
            var clientNumber = ClientNumberServant.CreateNumber("ClientAccount");
            if (clientNumber.ErrorCode != 0)
            {
                throw new Exception(clientNumber.ErrorMessage);
            }
            return string.Format("{0}{1}", DateTime.UtcNow.ToString("yyyyMMdd"), clientNumber.Value.ToString().PadLeft(4, '0'));
        }

        public static RegisterViewModel CheckClientByAccount(string account)
        {
            var tmp = ClientRecord.First<DetailsViewModel>(m => m.Account == account);
            RegisterViewModel vm = new RegisterViewModel()
            {
                ClientId = tmp.ClientID,
                Layer = tmp.Layer
            };
            return vm;
        }
        
        public static List<SelectListItem> GetClientCategoryData()
        {
            var categorySelectList = InitSelectList();
            categorySelectList.AddRange(ClientCategoryRecord.FindAll<ClientCategory>().Select(clientCategory => new SelectListItem()
            {
                Value = clientCategory.Id.ToString(),
                Text = clientCategory.Name
            }));
            return categorySelectList;
        }

        private static List<SelectListItem> InitSelectList()
        {
            List<SelectListItem> initSelectList = new List<SelectListItem>();
            initSelectList.Add(new SelectListItem() { Value = "", Text = "請選擇" });

            return initSelectList;
        }
    }
}





