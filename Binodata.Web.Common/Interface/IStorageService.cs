using System.IO;

namespace Binodata.Web.Common.Interface
{
    public interface IStorageService
    {
        void Save(Stream stream, string filename);
        void Save(string base64, string filename);
        byte[] Load(string filename);
        void Remove(string filename);
    }
}