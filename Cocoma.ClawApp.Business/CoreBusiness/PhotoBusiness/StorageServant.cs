using Cocoma.ClawApp.Business.CoreBusiness.PhotoBusiness.Model;
using Cocoma.ClawApp.Business.DBBusiness;

namespace Cocoma.ClawApp.Business.CoreBusiness.PhotoBusiness
{
    public static class StorageServant
    {
        public static void Save(string filename, string base64)
        {
            if (StorageRecord.Any(m => m.FileName == filename))
                StorageRecord.UpdateFirst( m => m.FileName == filename, new Blob { FileName = filename, Base64 = base64 });
            else
                StorageRecord.Create(new Blob { FileName = filename, Base64 = base64 });
        }

        public static string Load(string filename)
        {
            return StorageRecord.First( m => m.FileName == filename).Base64;
        }

        public static void Delete(string filename)
        {
            StorageRecord.DeleteFirst( m=> m.FileName == filename  );
        }
    }
}
