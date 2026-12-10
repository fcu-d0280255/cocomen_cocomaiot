using Binodata.ClawDevice.Management.Business.Attribute;
using Binodata.IoT.Cocoma.Entities.EF;
using Binodata.IoT.Library.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.RentBusiness.ViewModel
{
    public class CreateRentViewModel : IValidatableObject
    {
        #region AutoMap

        [Required]
        [DisplayName("系統收租")]
        public int PayType { get; set; }

        [Required]
        [DisplayName("收租日")]
        [FinalMonthlyPayDay]
        public int FinalMonthlyPayDay { get; set; }

        [Required]
        [DisplayName("租金")]
        [PayTWD]
        public int PayTWD { get; set; }
        
        public System.DateTime CreateDateTime { get; set; }

        public System.DateTime UpdateDateTime { get; set; }

        #endregion

        #region ExtraMap
        /// <summary>
        /// 取代ClientId
        /// </summary>
        [Required]
        [DisplayName("全名")]
        public Guid ClientGuid { get; set; }

        /// <summary>
        /// 下拉選單
        /// </summary>
        public IEnumerable<SelectListItem> ClientsSelectList { get; set; }

        #endregion

        #region ctor and validation
        public CreateRentViewModel()
        {
            CreateDateTime = UpdateDateTime = DateTime.UtcNow;
        }

        /// <summary>
        /// Server side validation
        /// </summary>
        /// <param name="validationContext"></param>
        /// <returns></returns>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            switch (PayType)
            {
                case 0:
                    if (PayTWD != 0)
                        yield return new ValidationResult(
                            "系統收租為否時,租金應為0",
                            new[] { "PayTWD" });

                    if (FinalMonthlyPayDay != 0)
                        yield return new ValidationResult(
                            "系統收租為否時,收租日應為0",
                            new[] { "FinalMonthlyPayDay" });
                    break;
                case 1:
                    if (PayTWD <= 0)
                        yield return new ValidationResult(
                            "系統收租為是時,租金應大於0",
                            new[] { "PayTWD" });
                    if (FinalMonthlyPayDay < 1 || FinalMonthlyPayDay > 28)
                        yield return new ValidationResult(
                            "系統收租為是時,收租日應大於0",
                            new[] { "FinalMonthlyPayDay" });
                    break;
                default:
                    yield return new ValidationResult(
                        "系統收租錯誤,應為是或否",
                        new[] { "PayType" });
                    break;
            }
        }

        #endregion

    }
}
