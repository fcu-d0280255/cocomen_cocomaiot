using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace Binodata.Web.Common.Services
{
    public interface IStorageService
    {
        void Save(Stream input, string filename);
    }
}