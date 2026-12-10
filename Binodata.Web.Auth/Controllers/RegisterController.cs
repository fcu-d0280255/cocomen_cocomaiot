using System;
using System.Web.Mvc;
using System.Threading.Tasks;

using Binodata.Libary.Utility;
using Binodata.Web.Auth.Extensions.Confirm;
using Binodata.Web.Common.Communicate;
using Binodata.Web.Common.Models;
using Binodata.Web.Auth.Services;


namespace Binodata.Web.Auth.Controllers
{

    public partial class RegisterController : Controller
    {
        /// <summary>
        /// 註冊即生效
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> DirectConfirm(WebOptional optional)
        {
            return await Validate<RegisterModel>( optional, async (model) => {

                return await this.DirectConfirm(model);
            });
        }


        /// <summary>
        /// 註冊後手動審核
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> CreateOnly(WebOptional optional)
        {
            return await Validate<RegisterModel>(optional, async (model) => {

                return await this.CreateOnly(model);
            });
        }

        /// <summary>
        ///  OTP認證
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> OTPConfirm(WebOptional optional)
        {
            return await Validate<RegisterModel>(optional, async (model) => {

                return await this.OTPConfirm(model);
            });
        }

        /// <summary>
        ///  刪除帳號
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> Delete(WebOptional optional)
        {
            return await Validate<DeleteModel>(optional, async (model) => {

                return await this.Delete(model);
            });
        }
    }

    public partial class RegisterController : Controller
    {
        private async Task<ActionResult> Validate<Model>(WebOptional optional, Func<Model, Task<string>> func)
            where Model : AbstractEncryptionDTO, new()
        {
            VOptional<Model> model = optional.Get<Model>();
            if (model)
                return Content(await func(model.Value));
            else
                return Content(WebOptional.Error(model.ErrorMessage));
        }
    }







        /// <summary>
        /// 註冊後,發送認證網址至Email
        /// </summary>
    public partial class RegisterController
    {
        [HttpPost]
        public async Task<ActionResult> EmailUrlConfirm(WebOptional optional)
        {
            VOptional<RegisterModel> model = optional.Get<RegisterModel>();
            if (model)
                return await EmailUrlConfirmHelper(model.Value);
            else
                return Content(WebOptional.Error(model.ErrorMessage));
        }

        private async Task<ActionResult> EmailUrlConfirmHelper(RegisterModel model)
        {
            var result = await this.CreateUser(model);
            if (result)
                await this.SendEmailConfirmUrl( result.Value.Id, Url.Action("EmailConfirm"));

            return result ? Content(model.Stringify()) : Content(WebOptional.Error(result.ErrorMessage));
        }

        public async Task<ActionResult> EmailConfirm(string ec)
        {
            var result = await this.ConfirmEmailCode(ec);
            if (result)
                return Content("驗證成功");
            else
                return Content("驗證失敗");
        }
    }

    /// <summary>
    /// 註冊後,發送OTP至Email,預定廢棄,改成送認證網址取代
    ///</summary>
    public partial class RegisterController
    {
        [HttpPost]
        public async Task<ActionResult> EmailOTPConfirm(WebOptional optional)
        {
            VOptional<RegisterModel> model = optional.Get<RegisterModel>();
            if (model)
                return await EmailOTPConfirmHelper(model.Value);
            else
                return Content(WebOptional.Error(model.ErrorMessage));
        }

        private async Task<ActionResult> EmailOTPConfirmHelper(RegisterModel model)
        {
            var result = await this.CreateUser(model);
            if (result)
                await this.SendEmailConfirmCode(result.Value.Id);

            return result ? Content(RegisterResult.OK()) : Content(WebOptional.Error(result.ErrorMessage));
        }


        /*public ActionResult Debug()
        {
            var result = AuthenticationService.RegisterDirectConfirm( new RegisterModel {

                Account = "Qoo",
                Email = "Qoo@q.com",
                Password = "123456",
                NickName = "Qoo",
                Role = "member"
            } );
            if (result)
                return Content("success");
            else
                return Content(result.ErrorMessage);
        }*/
    }

}









