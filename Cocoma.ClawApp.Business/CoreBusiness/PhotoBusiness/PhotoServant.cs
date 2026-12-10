using System;
using System.Transactions;
using Cocoma.ClawApp.Business.CoreBusiness.PhotoBusiness.ViewModel;
using Cocoma.ClawApp.Business.DBBusiness;
using Binodata.Web.Common.Interface;
using System.Collections.Generic;
using System.Linq;
using System.Web.Configuration;

namespace Cocoma.ClawApp.Business.CoreBusiness.PhotoBusiness
{
    public static class PhotoServant
    {
        private static string PicPath = "http://" + WebConfigurationManager.AppSettings["FTPpath"] + "/upload/Prize/";
#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
        internal static List<Models.PrizePhoto> Photos = new List<Models.PrizePhoto>();
#endif

        public static long Create(string fileName)
        {
            using (TransactionScope trans = new TransactionScope())
            {
                long id;

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
                Models.PrizePhoto photo1 = new Models.PrizePhoto
                {
                    Id = PhotoServant.Photos.OrderBy(m => m.Id).Select(m => m.Id).LastOrDefault() + 1,
                    FileName = fileName
                };
                PhotoServant.Photos.Add(photo1);
                id = Convert.ToInt64(photo1.Id);
#endif
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
                var photo = PhotoRecord.Create(new CreateViewModel { FileName = "" });

                PhotoRecord.UpdateFirst(m => m.Id == photo.Id, new { FileName = fileName });

                id = photo.Id;
#endif
                trans.Complete();

                return id;
            }
        }

        public static void Delete(this IStorageService storage, long Id)
        {
            using (TransactionScope trans = new TransactionScope())
            {
#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
                Models.PrizePhoto photo = PhotoServant.Photos.FirstOrDefault(m => m.Id == Id.ToString());
                if (photo != null)
                {
                    PhotoServant.Photos.Remove(photo);
                    storage.Remove(photo.FileName);
                }
#endif
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
                storage.Remove(PhotoRecord.DeleteFirst(m => m.Id == Id).FileName);
#endif
                trans.Complete();
            }
        }

        public static List<Models.PrizePhoto> ConnectPhotoWith(Models.Prize prize, List<string> photo_ids)
        {
            List<Models.PrizePhoto> photos;

            if (prize == null)
                return new List<Models.PrizePhoto>();

            using (TransactionScope trans = new TransactionScope())
            {
#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
                photos = Photos.Where(m => photo_ids.Contains(m.Id.ToString()))
                               .ToList();
                foreach (var photo in photos)
                {
                    photo.PrizeId = prize.Id;
                }
#endif
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
                long prize_id = Convert.ToInt64(prize.Id);
                PhotoRecord.Update(m => photo_ids.Contains(m.Id.ToString()),
                                   entity =>
                                   {
                                       entity.PrizeId = prize_id;
                                   });
                photos = PhotoRecord.Find(m => photo_ids.Contains(m.Id.ToString()),
                                          m =>
                                          new Models.PrizePhoto
                                          {
                                              Id = m.Id.ToString(),
                                              FileName = m.FileName,
                                              PrizeId = m.PrizeId.HasValue ? m.PrizeId.ToString() : string.Empty
                                          });
#endif
                trans.Complete();

                return photos;
            }
        }

        public static Models.Photo GetBy(string id)
        {
            Models.Photo photo;

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            photo = Photos.Where(m => m.Id == id)
                          .FirstOrDefault();
#endif
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            long photo_id = Convert.ToInt64(id);
            // 垃圾設計
            photo = PhotoRecord.Find(
                m => m.Id == photo_id,
                m => new Models.Photo()
                {
                    Id = m.Id.ToString(),
                    FileName = m.FileName,
                }).FirstOrDefault();
#endif

            return photo;
        }

        public static List<Models.PrizePhoto> ListBy(string PrizeId, bool IsVoucher)
        {
            List<Models.PrizePhoto> list;

#if DEBUG || (ALPHA_TEST && MEMORY_DATABASE)
            list = Photos.Where(m => m.PrizeId == PrizeId)
                         .ToList();
#endif
#if (!DEBUG || ALPHA_TEST) && !MEMORY_DATABASE
            long id = Convert.ToInt64(PrizeId);
            list = PhotoRecord.Find(
                m => !IsVoucher ?
                     m.PrizeId == id :
                     m.VirtualId == id,
                m => new Models.PrizePhoto()
                {
                    Id = m.Id.ToString(),
                    FileName = m.FileName,
                    PrizeId = !IsVoucher ? m.PrizeId.ToString() : m.VirtualId.ToString(),
                    Url = PicPath + m.FileName
                }).ToList();
#endif

            return list;
        }

        public static void GC(this IStorageService stroage)
        {
            var no_ownership_photos = PhotoRecord.Find<PrizeBusiness.ViewModel.Photo>(m => m.PrizeId.HasValue == false);
            foreach (var photo in no_ownership_photos)
                stroage.Delete(photo.Id);
        }
    }
}
