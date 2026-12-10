using System;
using System.Linq;
using System.Web.Mvc;
using System.Threading.Tasks;

using Binodata.Web.Auth.Models;
using Binodata.Web.Extensions.Identity;
using Binodata.Web.Auth.Extensions.Confirm;
using Binodata.Web.Common.Communicate;
using Binodata.Libary.Utility;
using Binodata.Web.Common.Models;


namespace Binodata.Web.Auth.Controllers
{
    public class ApplicationUserViewModel
    {
        public ApplicationUser User { get; set; }
        public string Roles { get; set; }
    }

    public class ManageAccountController : Controller
    {
        public ActionResult Index()
        {
            return View( this.UserManager().Users.ToList().Select(Convert) );
        }

        [HttpPost]
        public async Task<ActionResult> ResetPassword(WebOptional optional)
        {
            VOptional<ResetPasswordModel> model = optional.Get<ResetPasswordModel>();
            if (model)
                return await ResetPasswordHelper( model.Value );
            else
                return Content(WebOptional.Error(model.ErrorMessage));
        }

        public async Task<ActionResult> Comfirm(string id)
        {
            await this.ConfirmEmailDirect(id);
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Delete(string id)
        {
            var user = await this.UserManager().FindByIdAsync(id);

            await this.UserManager().DeleteAsync(user);
            return RedirectToAction("Index");
        }

        public ActionResult DeleteAll()
        {
            using (var db = new ApplicationDbContext())
            {
                db.Database.CommandTimeout = 300;
                db.Database.Delete();
            }

            return RedirectToAction("Index");
        }

        private static ApplicationUserViewModel Convert(ApplicationUser user)
        {
            string roles = string.Empty;
            foreach (string roleName in user.Roles())
                roles += roleName;

            return new ApplicationUserViewModel { User = user, Roles = roles };
        }

        private async Task<ActionResult> ResetPasswordHelper(ResetPasswordModel model)
        {
            try
            {
                var user = await this.UserManager().FindByNameAsync(model.Account);
                string code = await this.UserManager().GeneratePasswordResetTokenAsync(user.Id);
                var result = await this.UserManager().ResetPasswordAsync(user.Id, code, model.Password);
                if (result.Succeeded == false)
                    throw new Exception(string.Join("---", result.Errors));
            }
            catch (Exception ex)
            {
                return Content(WebOptional.Error(ex.Message));
            }
            return Content(new ResetPasswordResult { }.Stringify());
        }
    }
}