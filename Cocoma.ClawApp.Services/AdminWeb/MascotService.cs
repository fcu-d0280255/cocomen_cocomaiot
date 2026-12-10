using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using Cocoma.ClawApp.Services.Contracts.AdminWeb;
using Cocoma.ClawApp.Services.Common;
using Cocoma.ClawApp.Business.Common;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;
using Cocoma.Member.Entities;
using Binodata.IoT.Cocoma.Entities.EF;

namespace Cocoma.ClawApp.Services.AdminWeb
{
    public class MascotService : BaseService<Beacon>, IMascotService
    {
        /// <summary>
        /// service
        /// </summary>
        /// <param name="dbModel">dbmodel</param>
        public MascotService(COCOMA_MEMBER_DBEntities dbModel, BINODATA_IOT_COCOMAEntities iotDbModel)
            : base(dbModel, iotDbModel)
        {

        }

        /// <summary>
        /// List
        /// </summary>
        /// <param name="search">search</param>
        /// <returns></returns>
        public PageResult<MascotListVm> GetList(SearchVm search)
        {
            // mascot data
            var mascotData = DbModel.Mascot
                .Include(x => x.MascotDay)
                .Include(x => x.MascotGrade)
                .Include(x => x.Interact)
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedDate)
                .Where(x => x.IsEnabled && x.LocationGuid.HasValue);

            // mascot to list
            var data = mascotData.ToList();

            // 店家data + search
            var storeData = GetLocationList(data.Select(x => x.LocationGuid.Value));

            var pageData = data.Join(
                storeData,
                x => x.LocationGuid,
                l => l.PageId,
                (x, l) => new MascotListVm()
                {
                    MascotId = x.MascotId,
                    Name = x.Name,
                    DayName = x.MascotDay.Name,
                    InteractName = x.Interact != null ? x.Interact.Name : string.Empty,
                    Grade = x.MascotGrade.Grade,
                    Hp = x.Hp,
                    Exp = x.Exp,
                    Hits = x.Hits,
                    IsPublish = x.IsPublish,
                    LocationGuid = x.LocationGuid,
                    LocationName = l.PageName
                });

            // search mascot data
            if (!string.IsNullOrEmpty(search.KeyWord))
            {
                pageData = pageData.Where(x => x.Name.Contains(search.KeyWord)
                                            || x.DayName.Contains(search.KeyWord)
                                            || x.LocationName.Contains(search.KeyWord)
                );
            }

            // sorting
            pageData = QueryHelper.Sorting(pageData.AsQueryable(), search.Sorting, search.SortingDesc);

            // page result
            return QueryHelper.ToPageResult(pageData.AsQueryable(), search);
        }

        /// <summary>
        /// Create-Save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="userId">user account</param>
        /// <returns></returns>
        public Result<string> GetCreateSave(MascotDetailVm vmD, string userId)
        {
            Result<string> result = new Result<string>(false);
            try
            {
                var data = new Mascot();
                data.MascotId = Guid.NewGuid();
                data.Name = vmD.Name;
                data.GradeId = vmD.GradeId;
                data.Hp = vmD.Hp;
                data.Exp = vmD.Exp;
                data.Hits = 0;
                data.PhotoId = vmD.PhotoId;
                data.CreatedBy = userId;
                data.CreatedDate = DateTime.UtcNow.ToTaipeiTime();
                data.UpdatedBy = userId;
                data.UpdatedDate = DateTime.UtcNow.ToTaipeiTime();
                data.IsPublish = vmD.IsPublish;
                data.IsEnabled = true;
                data.LocationGuid = vmD.LocationGuid;
                data.DayId = vmD.DayId;
                data.InteractId = vmD.InteractId;

                if (vmD.MascotGradeArea != null && vmD.MascotGradeArea.FirstOrDefault() != null)
                {
                    data.MascotGradeArea = vmD.MascotGradeArea.Select(x => new MascotGradeArea()
                    {
                        AreaId = Guid.NewGuid(),
                        MascotId = data.MascotId,
                        StartNumber = x.StartNumber,
                        EndNumber = x.EndNumber,
                        RelMascotGradeAreaPhoto = x.MascotGradeAreaPhoto.Select(c => new RelMascotGradeAreaPhoto()
                        {
                            TypeId = c.TypeId,
                            PhotoId = c.PhotoId
                        }).ToList()
                    }).ToList();
                }

                DbModel.Mascot.Add(data);
                DbModel.SaveChanges();

                result.Success = true;
                result.Id = data.MascotId.ToString();
            }
            catch (Exception e)
            {
                result.Message = e.Message;
            }
            return result;
        }

        /// <summary>
        /// Detail
        /// </summary>
        /// <param name="id">mascot Id</param>
        /// <returns></returns>
        public MascotDetailVm GetDetail(Guid id)
        {
            var data = DbModel.Mascot
                .Include(x => x.MascotDay).Include(x => x.MascotGrade).Include(x => x.MascotGradeArea)
                .Where(x => x.MascotId == id).FirstOrDefault();
            if (data != null)
            {
                var pageData = new MascotDetailVm();
                pageData.MascotId = data.MascotId;
                pageData.LocationGuid = data.LocationGuid;
                pageData.DayId = data.DayId;
                pageData.InteractId = data.InteractId;
                pageData.Name = data.Name;
                pageData.GradeId = data.GradeId;
                pageData.Hp = data.Hp;
                pageData.Exp = data.Exp;
                pageData.Hits = data.Hits;
                pageData.IsPublish = data.IsPublish;
                pageData.PhotoId = data.PhotoId;
                pageData.CreatedBy = data.CreatedBy;
                pageData.CreatedDate = data.CreatedDate;
                pageData.UpdatedBy = data.UpdatedBy;
                pageData.UpdatedDate = data.UpdatedDate;
                pageData.MascotGradeArea = data.MascotGradeArea.Select(x => new MascotGradeAreaVm()
                {
                    AreaId = x.AreaId,
                    StartNumber = x.StartNumber,
                    EndNumber = x.EndNumber,
                    MascotGradeAreaPhoto = x.RelMascotGradeAreaPhoto.Select(c => new MascotGradeAreaPhotoVm()
                    {
                        TypeId = c.TypeId,
                        PhotoId = c.PhotoId
                    }).ToList()
                }).ToList();

                return pageData;
            }
            return null;
        }

        /// <summary>
        /// Edit-Save
        /// </summary>
        /// <param name="vmD">view model</param>
        /// <param name="userId">user account</param>
        /// <returns></returns>
        public Result<string> GetEditSave(MascotDetailVm vmD, string userId)
        {
            Result<string> result = new Result<string>(false);
            try
            {
                var data = DbModel.Mascot
                    .Include(x => x.MascotDay)
                    .Include(x => x.MascotGrade)
                    .Include(x => x.MascotGradeArea)
                    .Include(x => x.Interact)
                    .Where(x => x.MascotId == vmD.MascotId)
                    .FirstOrDefault();

                if (data != null)
                {
                    // 先刪除
                    foreach(var item in data.MascotGradeArea)
                    {
                        item.RelMascotGradeAreaPhoto.Clear();
                        DbModel.SaveChanges();
                    }

                    DbModel.MascotGradeArea.RemoveRange(data.MascotGradeArea);
                    DbModel.SaveChanges();

                    data.Name = vmD.Name;
                    data.GradeId = vmD.GradeId;
                    data.Hp = vmD.Hp;
                    data.Exp = vmD.Exp;
                    data.PhotoId = vmD.PhotoId;
                    data.UpdatedBy = userId;
                    data.UpdatedDate = DateTime.UtcNow.ToTaipeiTime();
                    data.IsPublish = vmD.IsPublish;
                    data.LocationGuid = vmD.LocationGuid;
                    data.DayId = vmD.DayId;
                    data.InteractId = vmD.InteractId;

                    if (vmD.MascotGradeArea != null && vmD.MascotGradeArea.FirstOrDefault() != null)
                    {
                        data.MascotGradeArea = vmD.MascotGradeArea.Select(x => new MascotGradeArea()
                        {
                            AreaId = Guid.NewGuid(),
                            MascotId = data.MascotId,
                            StartNumber = x.StartNumber,
                            EndNumber = x.EndNumber,
                            RelMascotGradeAreaPhoto = x.MascotGradeAreaPhoto.Select(c => new RelMascotGradeAreaPhoto()
                            {
                                TypeId = c.TypeId,
                                PhotoId = c.PhotoId
                            }).ToList()
                        }).ToList();
                    }

                    DbModel.SaveChanges();

                    result.Success = true;
                    result.Id = data.MascotId.ToString();
                }
            }
            catch (Exception e)
            {
                result.Message = e.Message;
            }
            return result;
        }

        #region 共用

        /// <summary>
        /// 入店觸發機率與每日獲得次數
        /// </summary>
        /// <returns></returns>
        public List<GuidNameVm> GetMascotDayList()
        {
            var data = DbModel.MascotDay
                .OrderByDescending(x => x.CreatedDate)
                .Where(x => x.IsEnabled)
                .AsNoTracking()
                .Select(x => new GuidNameVm()
                {
                    PageId = x.DayId,
                    PageName = x.Name
                });
            return data.ToList();
        }

        /// <summary>
        /// 吉祥物等級表
        /// </summary>
        /// <returns></returns>
        public List<GuidNameVm> GetMascotGradeList()
        {
            var data = DbModel.MascotGrade
                .AsNoTracking()
                .OrderBy(x => x.Grade)
                .Select(x => new GuidNameVm()
                {
                    PageId = x.GradeId,
                    PageName = x.Grade.ToString()
                });
            return data.ToList();
        }

        /// <summary>
        /// 獎品獲得率
        /// </summary>
        /// <returns></returns>
        public List<GuidNameVm> GetInteractList()
        {
            var data = DbModel.Interact
                .AsNoTracking()
                .OrderBy(x => x.CreatedDate)
                .Where(x => x.IsEnabled)
                .Select(x => new GuidNameVm()
                {
                    PageId = x.InteractId,
                    PageName = x.Name
                });
            return data.ToList();
        }

        /// <summary>
        /// 店家列表
        /// </summary>
        /// <param name="ids">locationGuid array</param>
        /// <param name="search">search</param>
        /// <returns></returns>
        private List<GuidNameVm> GetLocationList(IEnumerable<Guid> ids)
        {
            var data = IotDbModel.StoreLocations.AsNoTracking()
                .OrderByDescending(x => x.CreateDateTime)
                .Where(x => x.LocationGUID.HasValue && ids.Contains(x.LocationGUID.Value));

            var pageData = data.Select(x => new GuidNameVm()
            {
                PageId = x.LocationGUID.Value,
                PageName = x.LocationCode
            });
            return pageData.ToList();
        }

        #endregion
    }
}
