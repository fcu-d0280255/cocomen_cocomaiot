using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.Extension;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Business.CoreBusiness.Service
{
    public static class LoggerCheckModel
    {

        public static Optional<ModelStateDictionary> CheckViewModel(this Logger logger, Action<ModelStateDictionary> action)
        {
            return logger.TryCatch<ModelStateDictionary>(() =>
            {
                var modelState = new ModelStateDictionary();

                action(modelState);

                if (modelState.Any())
                    return Optional<ModelStateDictionary>.Ok(modelState);
                else
                    return Optional<ModelStateDictionary>.Error("資料正確");
            });
        }
    }
}
