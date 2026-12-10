using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using Binodata.Libary.Extensions;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.Exceptions;
using NLog;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace Cocoma.ClawApp.ShoppingMall.Web.Attribute
{
    
    public class ApiExceptionAttribute : 
        ExceptionFilterAttribute,
        Vistor</*DbEntityValidationException,*/ DbUpdateConcurrencyException, DbUpdateException, NotSupportedException, InvalidOperationException, FormatException, MethodAccessException, MemberAccessException, CountNotEnoughtException, CommException, Exception>
    {
        private string errorMessage = string.Empty;

        private static readonly Logger logger = LogManager.GetCurrentClassLogger();


        public override void OnException(ExceptionContext context)
        {
            context.Exception.Accept(this);

            //context.Response = new HttpResponseMessage(HttpStatusCode.OK);
            //context.Response.Content = new StringContent(errorMessage);
            //context.Response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json") { CharSet = Encoding.UTF8.WebName };
        }


        /// <summary>
        ///  TODO: 因為app會直接列印錯誤訊息
        ///  所以不能把直接錯誤訊息直接往app丟,所以必須寫log
        /// </summary>
        //public void visit(DbEntityValidationException exception)
        //{
        //    string result = string.Empty;
        //    foreach (var eve in exception.EntityValidationErrors)
        //    {
        //        result += "---" + eve.Entry.Entity.GetType().Name;
        //        foreach (var ve in eve.ValidationErrors)
        //        {
        //            result += "x" + ve.PropertyName;
        //            result += "x" + ve.ErrorMessage;
        //        }
        //    }
        //    errorMessage = JsonConvert.SerializeObject(Api.Error("其他錯誤( 01 )"));
        //    logger.Error( exception, result );
        //}
        
        public void visit(DbUpdateException exception)
        {
            errorMessage = JsonConvert.SerializeObject(Api.Error("其他錯誤( 02 )"));
        }

        public void visit(DbUpdateConcurrencyException exception)
        {
            errorMessage = JsonConvert.SerializeObject(Api.Error("其他錯誤( 03 )"));
        }

        public void visit(NotSupportedException exception)
        {
            errorMessage = JsonConvert.SerializeObject(Api.Error("其他錯誤( 04 )"));
        }

        public void visit(InvalidOperationException exception)
        {
            errorMessage = JsonConvert.SerializeObject(Api.Error("其他錯誤( 05 )" + exception.Message ));
        }

        public void visit(FormatException accptor)
        {
            errorMessage = JsonConvert.SerializeObject(Api.Error("其他錯誤( 06 )"));
        }

        public void visit(MethodAccessException exception)
        {
            errorMessage = JsonConvert.SerializeObject( Api.Error("驗證錯誤", ErrorCode.AuthenticateFails) );
        }

        public void visit(MemberAccessException exception)
        {
            errorMessage = JsonConvert.SerializeObject(Api.Error("會員未註冊", ErrorCode.UnRegister));
        }

        public void visit(CountNotEnoughtException accpexceptiontor)
        {
            errorMessage = JsonConvert.SerializeObject(Api.Error("次數不足", ErrorCode.CountNotEnought));
        }

        public void visit(CommException exception)
        {
            errorMessage = JsonConvert.SerializeObject(Api.Error( exception.ResultMessage, exception.ResultCode));
        }

        public void visit(Exception exception)
        {
            errorMessage = JsonConvert.SerializeObject(Api.Error("其他錯誤( 0x )" + exception.GetType() + "--" + exception.Message ));
        }
    }
}