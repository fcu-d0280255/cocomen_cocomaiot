using AutoMapper;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.Models;
using Cocoma.ClawApp.Business.Models.Mall;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Prize;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.User;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Cocoma.ClawApp.ShoppingMall.Web.ViewModels
{
    public class AutoMapperInstance
    {
        private static readonly IMapper mapper = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<MallPrize, PrizeList>();
            cfg.CreateMap<MallPrize, Business.CoreBusiness.Mall.ViewModels.MallPrize>();
            cfg.CreateMap<MallPrize, Business.CoreBusiness.Mall.ViewModels.MallPrizeDetailViewModel>();
            cfg.CreateMap<MallPrize, PrizeManagementList>();
            cfg.CreateMap<MallPrize, PrizeDetail>();
            cfg.CreateMap<MallPrizeOrderRecord, PrizeOrderRecordList>();
            cfg.CreateMap<MallPrizeOrderRecord, PrizeOrderRecordDetail>();
            cfg.CreateMap<Shipping, ShippingList>();
            cfg.CreateMap<Business.Models.Member, LoginView>()
               .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id))
               .ForMember(dest => dest.CoinDeposit, opt => opt.MapFrom(src => src.Profile.CurrencyPocket.GetAmount(CurrencyType.CoinPoint)))
               .ForMember(dest => dest.BallDeposit, opt => opt.MapFrom(src => src.Profile.BallPocket.TotalAmount));
            cfg.CreateMap<LoginView, Business.Models.Member>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.UserId));
        }).CreateMapper();

        /// <summary>
        /// 適合新增和查詢資料 的資料模型轉換
        /// </summary>
        /// <typeparam name="From">TSource</typeparam>
        /// <typeparam name="To">TDestination</typeparam>
        /// <param name="source">Source</param>
        /// <returns></returns>
        public static TDestination ConvertModel<TSource, TDestination>(TSource source)
        {
            return mapper.Map<TSource, TDestination>(source);
        }

        /// <summary>
        /// 適合新增和查詢資料 的資料模型轉換
        /// </summary>
        /// <typeparam name="From">TSource</typeparam>
        /// <typeparam name="To">TDestination</typeparam>
        /// <param name="source">Source</param>
        /// <param name="destination">Destination</param>
        /// <returns></returns>
        public static TDestination ConvertModel<TSource, TDestination>(TSource source, TDestination destination)
        {
            return mapper.Map<TSource, TDestination>(source, destination);
        }

        /// <summary>
        /// 適合查詢資料 List資料模型轉換
        /// </summary>
        /// <typeparam name="TSource">Source Type</typeparam>
        /// <typeparam name="TDestination">Destination Type</typeparam>
        /// <param name="srcList">source list</param>
        /// <returns></returns>
        public static List<TDestination> ConvertListModel<TSource, TDestination>(List<TSource> srcList)
        {
            return mapper.Map<List<TSource>, List<TDestination>>(srcList);
        }




        public static List<To> ConvertList<From, To>(IQueryable<From> query, Action<From, To> extraMapping)
        {
            List<From> dbms = query.ToList();
            IEnumerable<To> vms = dbms.Select(dbm =>
            {
                var vm = AutoMapperInstance.ConvertModel<From, To>(dbm);
                extraMapping(dbm, vm);
                return vm;
            });

            return vms.ToList();
        }
    }
}