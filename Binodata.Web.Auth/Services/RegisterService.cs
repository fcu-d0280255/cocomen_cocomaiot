using System;
using System.Web.Mvc;
using System.Threading.Tasks;

using Binodata.Libary.Utility;
using Binodata.Web.Auth.Models;
using Binodata.Web.Common.Models;
using Binodata.Web.Extensions.Identity;
using Binodata.Web.Common.Communicate;
using Binodata.Web.Auth.Extensions.Confirm;
using Binodata.Web.Auth.Utility;


//await thiz.UserManager().SendEmailAsync(result.Value.Id, "登入密碼", model.Password);
namespace Binodata.Web.Auth.Services
{
   
    public static class RegisterService
    {
        public static async Task<string> DirectConfirm(this Controller thiz, RegisterModel model)
        {
            return await thiz.CreateUser( model, async (user) => {

                await thiz.ConfirmEmailDirect(user.Id);
            } );
        }

        public static async Task<string> CreateOnly(this Controller thiz, RegisterModel model)
        {
            return await thiz.CreateUser(model, async (user) => {

                await Task.FromResult(0);
            });
        }

        public static async Task<string> OTPConfirm(this Controller thiz, RegisterModel model)
        {
            VOptional<bool> valid = OTPHistoryService.Confirm(model.Email, model.OTP);
            if (valid)
                return await thiz.DirectConfirm(model);
            else
                return WebOptional.Error(valid.ErrorMessage);
        }

        public static async Task<string> Delete(this Controller thiz, DeleteModel model)
        {
            var user = await thiz.UserManager().FindByNameAsync(model.Account);
            if (user == null)
                return DeleteResult.Create();

            var result = await thiz.UserManager().DeleteAsync(user);
            if (result.Succeeded)
                return DeleteResult.Create();
            else
                return WebOptional.Error( "Delete: " + string.Join("---", result.Errors));
        }

        private static async Task<string> CreateUser(this Controller thiz, RegisterModel model, Func<ApplicationUser, Task> func)
        {
            return await model.Confirm( async () => {

                var user = await thiz.CreateUser(model);
                if (user)
                {
                    await func(user.Value);
                    return RegisterResult.OK();
                }
                return WebOptional.Error(user.ErrorMessage);
            });
        }

        public static async Task< VOptional<ApplicationUser>> CreateUser(this Controller thiz, RegisterModel model)
        {
            ApplicationUser user = new ApplicationUser { UserName = model.Account, Email = model.Email, PhoneNumber = model.PhoneNumber , NickName = model.NickName, Log = model.ValidateType.ToString() };
            var result = await thiz.UserManager().CreateAsync(user, model.Password);
            if (result.Succeeded)
                return await thiz.AddRole(user, model.Role);
            else
                return VOptional<ApplicationUser>.Error( "Register: " + string.Join("---", result.Errors) );
        }

        private static async Task< VOptional<ApplicationUser>> AddRole(this Controller thiz, ApplicationUser user, string role)
        {
            var result = await thiz.UserManager().AddToRoleAsync(user.Id, role);
            if (result.Succeeded)
                return OptionalT.Ok(user);
            else
                return VOptional<ApplicationUser>.Error("Register: " + string.Join("---", result.Errors) );
        }
    }
}


