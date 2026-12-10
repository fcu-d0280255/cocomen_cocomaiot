using Binodata.ClawDevice.Management.Business.CoreBusiness.PhotoBusiness.ViewModel;
using Binodata.ClawDevice.Management.Business.DBBusiness;
using Binodata.IoT.Cocoma.Entities.EF;
using Binodata.Web.Common.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.PhotoBusiness
{
    public static class PhotoServant
    {
        public static long Create(Func<long, string> save)
        {
            using (TransactionScope trans = new TransactionScope())
            {
                var photo = PhotoRecord.Create(new CreateViewModel { FileName = "" });

                PhotoRecord.UpdateFirst(m => m.Id == photo.Id, new { FileName = save(photo.Id) });

                trans.Complete();
                return photo.Id;
            }
        }

        public static void Delete(this IStorageService stroage, long Id)
        {
            using (TransactionScope trans = new TransactionScope())
            {
                stroage.Remove(PhotoRecord.DeleteFirst(m => m.Id == Id).FileName);
                trans.Complete();
            }
        }
        //TODO Allen
        public static void GC(this IStorageService stroage)
        {
            //var no_ownership_photos = PhotoRecord.Find<PrizeBusiness.ViewModel.Photo>(m => m.PrizeId.HasValue == false);
            //foreach (var photo in no_ownership_photos)
            //    stroage.Delete(photo.Id);
        }
    }

    public class PhotoRecord : EntityAccess<BINODATA_IOT_COCOMAEntities, Picture>
    { }

}
