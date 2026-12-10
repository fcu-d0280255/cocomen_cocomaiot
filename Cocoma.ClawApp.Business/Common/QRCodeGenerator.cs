using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.Extension;
using Binodata.IoT.Library.Helper;
using NLog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Common
{
    public class QRCodeGenerator
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        /// <summary>
        /// Get QR Code Image
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static Optional<MemoryStream> GetQRCodeImage(string text)
        {
            return logger.TryCatch(() =>
            {
                QRCodeImageGenerator qrCodeGenerator = new QRCodeImageGenerator();

                MemoryStream stream = qrCodeGenerator.GererateImage(text);

                return Optional<MemoryStream>.Ok(stream);
            });
        }
    }
}
