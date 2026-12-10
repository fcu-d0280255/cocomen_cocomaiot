using AutoMapper;
using System.Collections.Generic;
using Cocoma.ClawApp.Business.CoreBusiness.CooperationVendorBusiness.ViewModels;
using Cocoma.ClawApp.Business.ViewModels;
using Cocoma.Member.Entities;
using Cocoma.ClawApp.Business.CoreBusiness.PhotoBusiness.Model;
using Cocoma.ClawApp.Business.CoreBusiness.AppointedStoreBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.ASAppAccountBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using System.Linq;
using System;
using Cocoma.ClawApp.Business.CoreBusiness.NewsBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel;
using Binodata.IoT.Library.Format.DateFormat;
using Cocoma.ClawApp.Business.CoreBusiness.CoinBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.BingoManagementBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.FourStarManagementBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.HomeBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.CoinManagementBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.APPVersionBusiness.ViewModels;
using static Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness.ViewModel.DetailsViewModel;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness.ViewModel;
using Cocoma.ClawApp.Business.CoreBusiness.IssueTicketBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.VirtualPrizeBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using Cocoma.ClawApp.Business.CoreBusiness.MemberMessageBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.LeaderboardBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.ProductBusiness.ViewModel;
using Cocoma.ClawApp.Business.CoreBusiness.SharedRewardBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.OrderBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.NewsTickerBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.VirtualBallBusiness.ViewModel;
using Cocoma.ClawApp.Business.CoreBusiness.TaskBusiness.ViewModels;
using Cocoma.ClawApp.Business.ViewModels.Mall.Prize;
using Cocoma.ClawApp.Business.Models.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.ViewModels.Mall.Catalog;

namespace Cocoma.ClawApp.Business
{
    public class AutoMapperInstance
    {
        private static readonly IMapper mapper = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Member.Entities.Member, GetProfileViewModel>();
            cfg.CreateMap<Member.Entities.Member, CoreBusiness.ProfileBusiness.ViewModel.EditViewModel>();
            cfg.CreateMap<Member.Entities.Member, GetBallViewModel>();
            cfg.CreateMap<Member.Entities.Member, NewGetBallViewModel>();
            cfg.CreateMap<Member.Entities.Member, GetLvlViewModel>();
            cfg.CreateMap<Member.Entities.Member, GetDepositViewModel>();
            cfg.CreateMap<CreateMemberViewModel, Member.Entities.Member>();
            cfg.CreateMap<Member.Entities.Member, CoreBusiness.ProfileBusiness.ViewModel.MemberPocketList>();
            cfg.CreateMap<Member.Entities.Member, DepositSubViewModel>();
            cfg.CreateMap<Member.Entities.Member, MemberViewModel>();
            cfg.CreateMap<Member.Entities.Member, CoreBusiness.ProfileBusiness.ViewModel.IndexViewModel>();
            cfg.CreateMap<Member.Entities.Member, CoreBusiness.ProfileBusiness.ViewModel.DetailsViewModel>();
            cfg.CreateMap<VIPDepositTask, DateStatusList>();

            cfg.CreateMap<CoreBusiness.CommTaskBusiness.ViewModels.CreateViewModel, CommTask>();

            cfg.CreateMap<CooperationVendors, CoreBusiness.CooperationVendorBusiness.ViewModels.CooperationSite>();
            cfg.CreateMap<CooperationVendors, CoreBusiness.CooperationVendorBusiness.ViewModels.IndexViewModel>();
            cfg.CreateMap<CooperationVendors, CoreBusiness.CooperationVendorBusiness.ViewModels.DetailsViewModel>();
            cfg.CreateMap<CooperationVendors, CoreBusiness.CooperationVendorBusiness.ViewModels.EditViewModel>();
            cfg.CreateMap<CoreBusiness.CooperationVendorBusiness.ViewModels.CreateViewModel, CooperationVendors>();

            cfg.CreateMap<Manager, CoreBusiness.ManagerBusiness.ViewModels.IndexViewModel>();
            cfg.CreateMap<Manager, CoreBusiness.ManagerBusiness.ViewModels.DetailsViewModel>();
            cfg.CreateMap<Manager, CoreBusiness.ManagerBusiness.ViewModels.EditViewModel>();
            cfg.CreateMap<CoreBusiness.ManagerBusiness.ViewModels.CreateViewModel, Manager>();
            cfg.CreateMap<Manager, CoreBusiness.ManagerBusiness.Models.AccountModel>();
            cfg.CreateMap<Manager, CoreBusiness.ClientBusiness.ViewModels.ClientManagerViewModel>();
            cfg.CreateMap<Manager, CoreBusiness.ClientBusiness.ViewModels.DetailClientManagerViewModel>();
            cfg.CreateMap<Manager, CoreBusiness.ClientBusiness.ViewModels.UpdateClientManagerViewModel>();
            cfg.CreateMap<CoreBusiness.ClientBusiness.ViewModels.CreateClientManagerViewModel, Manager>();
            cfg.CreateMap<ViewModels.AccountViewModel, Manager>();
            cfg.CreateMap<Manager, UpdateSettingClientManagerViewModel>();



            cfg.CreateMap<CoreBusiness.PrizeBusiness.ViewModel.CreateViewModel, Prize>();
            cfg.CreateMap<Prize, CoreBusiness.PrizeBusiness.ViewModel.IndexViewModel>();
            cfg.CreateMap<Prize, CoreBusiness.PrizeBusiness.ViewModel.PrizeBasicViewModel>();
            cfg.CreateMap<Prize, CoreBusiness.PrizeBusiness.ViewModel.DetailsViewModel>();
            cfg.CreateMap<Prize, CoreBusiness.PrizeBusiness.ViewModel.EditViewModel>();
            cfg.CreateMap<Prize, CoreBusiness.PrizeBusiness.ViewModel.IndexViewModel>();
            cfg.CreateMap<Prize, BasicPrizeApiViewModel>();
            cfg.CreateMap<Prize, ManageIndexRespondViewModel>();
            cfg.CreateMap<Prize, ManageEditRespondViewModel>();

            cfg.CreateMap<PrizeRule, CoreBusiness.PrizeBusiness.Model.PrizeResultModel>();

            cfg.CreateMap<CoreBusiness.BallBusiness.ViewModel.CreateQuanBallViewModel, Ball>();
            cfg.CreateMap<CoreBusiness.BallBusiness.ViewModel.CreateProbBallViewModel, Ball>();
            cfg.CreateMap<Ball, CoreBusiness.BallBusiness.ViewModel.IndexViewModel>();
            cfg.CreateMap<Ball, CoreBusiness.BallBusiness.ViewModel.ApiIndexViewModel>();
            cfg.CreateMap<Ball, CoreBusiness.BallBusiness.ViewModel.ApiDetailsViewModel>();
            cfg.CreateMap<Ball, CoreBusiness.BallBusiness.ViewModel.EditViewModel>();
            cfg.CreateMap<CoreBusiness.PrizeBusiness.Model.CreatePrizeRuleModel, PrizeRule>();
            cfg.CreateMap<CreateProbBallViewModel, Ball>();
            cfg.CreateMap<CreateQuanBallViewModel, Ball>();
            cfg.CreateMap<Ball, CoreBusiness.VirtualBallBusiness.ViewModel.IndexViewModel>();

            cfg.CreateMap<CoreBusiness.PhotoBusiness.ViewModel.CreateViewModel, Picture>();
            cfg.CreateMap<Picture, CoreBusiness.PrizeBusiness.ViewModel.Photo>();

            cfg.CreateMap<Blob, Storage>();

            cfg.CreateMap<Client, CoreBusiness.ClientBusiness.ViewModels.CooperationSite>();
            cfg.CreateMap<Client, CoreBusiness.ClientBusiness.ViewModels.IndexViewModel>();
            cfg.CreateMap<Client, CoreBusiness.ClientBusiness.ViewModels.DetailsViewModel>();
            cfg.CreateMap<Client, CoreBusiness.ClientBusiness.ViewModels.UpdateViewModel>();
            cfg.CreateMap<CoreBusiness.ClientBusiness.ViewModels.CreateViewModel, Client>();
            cfg.CreateMap<Client, CoreBusiness.HomeBusiness.ViewModels.IndexViewModel>();
            cfg.CreateMap<Client, CoreBusiness.ClientBusiness.ViewModels.ClientPocectExtend>();
            cfg.CreateMap<Client, UpdateSettingStoreViewModel>();
            cfg.CreateMap<Client, ClientDetailViewModel>();
            cfg.CreateMap<UpdateSettingStoreViewModel, Client>();
            cfg.CreateMap<Client, ClientBankViewModel>();
            cfg.CreateMap<Client, SharedRewardClient>();
            cfg.CreateMap<Client, ClientListViewModel>();

            cfg.CreateMap<Client, AppointedStoreViewModel>();
            cfg.CreateMap<RegisterViewModel, Client>();
            cfg.CreateMap<Client, AppointedStoreDetailViewModel>();
            cfg.CreateMap<Manager, AppointedStoreDetailManagerViewModel>();
            cfg.CreateMap<Manager, ASAppAccountViewModel>();
            cfg.CreateMap<ASAppAccountCreateViewModel, Manager>();
            cfg.CreateMap<DepositTask, DepositRecordViewModel>();
            cfg.CreateMap<MemberCreateAddressViewModel, MemberAddress>();
            cfg.CreateMap<MemberAddress, MemberAddressListViewModel>();
            cfg.CreateMap<NewsCreateViewModel, News>();
            cfg.CreateMap<News, NewsListViewModel>();
            cfg.CreateMap<News, NewsDetailViewModel>();
            cfg.CreateMap<News, NewsUpdateViewModel>();
            cfg.CreateMap<News, NewsMemberListViewModel>();
            cfg.CreateMap<ExchangeRecord, ExchangeIndexViewModel>();
            cfg.CreateMap<ExchangeRecord, ExchangeDetailViewModel>();
            cfg.CreateMap<ExchangeRecord, ExchangeApiUpdateViewModel>();
            cfg.CreateMap<ExchangeRecord, ClientVirtualPrizeExchangeListViewModel>();
            cfg.CreateMap<ExchangeRecord, ExchangeRecords>();
            cfg.CreateMap<ExchangeUpdateViewModel, Shipping>();
            cfg.CreateMap<ExchangeApiUpdateViewModel, MemberAddress>();
            cfg.CreateMap<ContactDataUpdateViewModel, MemberAddress>();
            cfg.CreateMap<DepositTask, MemberPoc>();
            cfg.CreateMap<ExchangeRecord, ExchangeShippingDataViewModel>();
            cfg.CreateMap<ClientCategory, CategoryViewModel>();
            cfg.CreateMap<Prize, CoinExchangeListViewModel>();

            cfg.CreateMap<View_PrizeRecord, AwardRecordListViewModel>();
            cfg.CreateMap<View_VirtualExchangeRecord, View_VirtualRecordListViewModel>();
            cfg.CreateMap<View_VirtualExchangeRecord, VirtualExchangeRecordWebListViewModel>();


            cfg.CreateMap<BingoSubject, BingoManagementIndexViewModel>();
            cfg.CreateMap<FourStarSubject, FourStarManagementIndexViewModel>();

            cfg.CreateMap<LotteryPocketViewModel, LotteryPocket>();
            cfg.CreateMap<LotteryManagement, LotteryManagementListViewModel>();
            cfg.CreateMap<LotteryManagement, LotteryPrizeListApiViewModel>();
            cfg.CreateMap<LotteryPocket, LotteryPrizePocketListApiViewModel>();

            cfg.CreateMap<DepositTask, DepositQRCodeListViewModel>();

            cfg.CreateMap<CoinWeightValue, CoinListViewModel>();
            cfg.CreateMap<CoinWeightValue, UpdateCoinProbValueViewModel>();

            cfg.CreateMap<APPVersion, APPVersionsViewModel>();
            cfg.CreateMap<APPVersion, APPVersionIndexViewModel>();
            cfg.CreateMap<APPVersion, APPVersionUpdateViewModel>();

            cfg.CreateMap<IssueTicket, IssueTicketListViewModel>();
            cfg.CreateMap<IssueTicket, IssueTicketDetailViewModel>();
            cfg.CreateMap<IssueTicket, IssueTicketUpdateViewModel>();
            cfg.CreateMap<IssueTicketCreateViewModel, IssueTicket>();
            cfg.CreateMap<IssueTicket, MemberChattingListViewModel>();
            cfg.CreateMap<IssueTicket, ChattingDetail>();

            cfg.CreateMap<VirtualPrize, VirtualPrizeListViewModel>();
            cfg.CreateMap<VirtualPrizeCreateViewModel, VirtualPrize>();
            cfg.CreateMap<VirtualPrize, VirtualPrizeUpdateViewModel>();
            cfg.CreateMap<VirtualExchangeRecord, VirtualExchangeRecordListViewModel>();
            cfg.CreateMap<VirtualExchangeRecord, ClientVirtualPrizeExchangeListViewModel>();
            cfg.CreateMap<VirtualPrize, BasicPrizeApiViewModel>();
            cfg.CreateMap<VirtualExchangeRecord, VirtualExchangeRecordWebListViewModel>();
            cfg.CreateMap<VirtualExchangeRecord, VirtualExchangeQRListViewModel>();

            cfg.CreateMap<ActivityPrizeLog, ActivityPrizeLogListViewModel>();
            cfg.CreateMap<ActivityPrizeTitle, ActivityPrizeTitleViewModel>();
            cfg.CreateMap<ActivityPrizeRule, ActivityPrizeRuleViewModel>();
            cfg.CreateMap<ActivityPrize, ActivityPrizeListViewModel>();

            cfg.CreateMap<MemberMessage, MemberMessageListViewModel>();
            cfg.CreateMap<MemberMessageCreateViewModel, MemberMessage>();
            cfg.CreateMap<MemberMessage, MemberMessageListApiViewModel>();
            cfg.CreateMap<MemberMessage, MemberMessageDetailViewModel>();
            cfg.CreateMap<MemberMessage, MemberChattingListViewModel>();
            cfg.CreateMap<MemberMessage, ChattingDetail>();

            cfg.CreateMap<Leaderboard, LeaderboardListViewModel>();

            cfg.CreateMap<Product, PocketProductListViewModel>();
            cfg.CreateMap<PocketProductCreateViewModel, Product>();
            cfg.CreateMap<Product, PocketProductUpdateViewModel>();

            cfg.CreateMap<SharedReward, SharedRewardListViewModel>();
            cfg.CreateMap<SharedReward, SharedRewardUpdateViewModel>();

            cfg.CreateMap<Order, OrderResultViewModel>();
            cfg.CreateMap<Order, PurchaseOrderListViewModel>();
            cfg.CreateMap<Order, PurchaseOrderDetailViewModel>();
            cfg.CreateMap<Order, PurchaseOrderUpdateOneStatusViewModel>();

            cfg.CreateMap<SharedRewardCommonInfo, ClientSharedRewardInfoViewModel>();
            cfg.CreateMap<SharedRewardFileLog, SharedRewardFileLogListViewModel>();
            cfg.CreateMap<SharedRewardRecord, SharedRewardRecordViewModel>();

            cfg.CreateMap<NewsTicker, NewsTickerListViewModel>();

            cfg.CreateMap<TaskList, TaskListViewModel>();
            cfg.CreateMap<TaskCreateViewModel, TaskList>();
            cfg.CreateMap<TaskList, TaskListApiViewModel>();

            #region ==== Shopping Mall ====
            #region ==== Model and Entity Framework ====
            cfg.CreateMap<Member.Entities.Member, Models.Member>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Account))
               .ForMember(dest => dest.Token, opt => opt.MapFrom(src => src.PushToken));
            cfg.CreateMap<Models.Member, Member.Entities.Member>()
               .ForMember(dest => dest.Account, opt => opt.MapFrom(src => src.Id))
               .ForMember(dest => dest.PushToken, opt => opt.MapFrom(src => src.Token));
            cfg.CreateMap<Models.MemberCurrencyPocketItem, MemberPocket>()
               .ForMember(dest => dest.PocketId, opt => opt.MapFrom(src => src.Id))
               .ForMember(dest => dest.CurrencyId, opt => opt.MapFrom(src => src.Category));
            cfg.CreateMap<MemberPocket, Models.MemberCurrencyPocketItem>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PocketId))
               .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.CurrencyId));
            cfg.CreateMap<Models.MemberBallPocketItem, BallPocket>()
               .ForMember(dest => dest.PocketId, opt => opt.MapFrom(src => src.Id))
               .ForMember(dest => dest.Ball_Id, opt => opt.MapFrom(src => Convert.ToInt64(src.BallId)));
            cfg.CreateMap<BallPocket, Models.MemberBallPocketItem>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PocketId))
               .ForMember(dest => dest.BallId, opt => opt.MapFrom(src => src.Ball_Id));
            cfg.CreateMap<Models.PrizePhoto, Picture>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Convert.ToUInt64(src.Id)))
               .ForMember(dest => dest.PrizeId, opt => opt.Ignore());
            cfg.CreateMap<Picture, Models.PrizePhoto>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()))
               .ForMember(dest => dest.PrizeId, opt => opt.Ignore());
            cfg.CreateMap<Models.Mall.MallCatalog, Member.Entities.MallCatalog>()
               .ForMember(dest => dest.Parent, opt => opt.Ignore())
               .ForMember(dest => dest.Children, opt => opt.Ignore());
            cfg.CreateMap<Member.Entities.MallCatalog, Models.Mall.MallCatalog>()
               .ForMember(dest => dest.Parent, opt => opt.MapFrom(src => src.ParentId != null ? new Models.Mall.MallCatalog(src.ParentId) : null))
               .ForMember(dest => dest.Children, opt => opt.Ignore());
            cfg.CreateMap<Picture, Models.PrizePhoto>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()))
               .ForMember(dest => dest.PrizeId, opt => opt.Ignore());
            cfg.CreateMap<Models.Prize, Prize>();
            //.ForMember(dest => dest.Id, opt => opt.Ignore())
            //.ForMember(dest => dest.GUID, opt => opt.MapFrom(src => src.Id));
            cfg.CreateMap<MallPrize, Prize>()
               .ForMember(dest => dest.Id, opt => opt.Ignore())
               .ForMember(dest => dest.Publish, opt => opt.MapFrom(src => src.IsPublic))
               .ForMember(dest => dest.ShippingType, opt => opt.MapFrom(src => ReceivingWayToExchangeTypeName(src.RestrictedReceivingWay)))
               .ForMember(dest => dest.CreateDateTime, opt => opt.MapFrom(src => src.CreateTime))
               .ForMember(dest => dest.UpdateDateTime, opt => opt.MapFrom(src => src.ModifyTime))
               .ForMember(dest => dest.KeepDays, opt => opt.MapFrom(src => src.ExpirationDays))
               .ForMember(dest => dest.ClinetGUID, opt => opt.MapFrom(src => src.ClientId));
            cfg.CreateMap<Prize, MallPrize>()
               .ForMember(dest => dest.IsPublic, opt => opt.MapFrom(src => src.Publish))
               .ForMember(dest => dest.IsVoucher, opt => opt.MapFrom(src => src.AttributeId == (int)PrizeAttributeName.Virtual))
               .ForMember(dest => dest.RestrictedReceivingWay, opt => opt.MapFrom(src => ExchangeTypeNameToReceivingWay((ExchangeTypeName)src.ShippingType)))
               .ForMember(dest => dest.CreateTime, opt => opt.MapFrom(src => src.CreateDateTime))
               .ForMember(dest => dest.ModifyTime, opt => opt.MapFrom(src => src.UpdateDateTime))
               .ForMember(dest => dest.ExpirationDays, opt => opt.MapFrom(src => src.KeepDays))
               .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClinetGUID));
            cfg.CreateMap<MallPrize, VirtualPrize>()
               .ForMember(dest => dest.Id, opt => opt.Ignore())
               .ForMember(dest => dest.Publish, opt => opt.MapFrom(src => src.IsPublic))
               .ForMember(dest => dest.ShippingType, opt => opt.MapFrom(src => ReceivingWayToExchangeTypeName(src.RestrictedReceivingWay)))
               .ForMember(dest => dest.CreateDateTime, opt => opt.MapFrom(src => src.CreateTime))
               .ForMember(dest => dest.UpdateDateTime, opt => opt.MapFrom(src => src.ModifyTime))
               .ForMember(dest => dest.DueDateTime, opt => opt.MapFrom(src => src.DueDate != null ? src.DueDate : DateTime.UtcNow.AddDays(7)))
               .ForMember(dest => dest.KeepDays, opt => opt.MapFrom(src => src.ExpirationDays))
               .ForMember(dest => dest.ClientGUID, opt => opt.MapFrom(src => src.ClientId));
            cfg.CreateMap<VirtualPrize, MallPrize>()
               .ForMember(dest => dest.IsPublic, opt => opt.MapFrom(src => src.Publish))
               .ForMember(dest => dest.IsVoucher, opt => opt.MapFrom(src => src.AttributeId == (int)PrizeAttributeName.Virtual))
               .ForMember(dest => dest.RestrictedReceivingWay, opt => opt.MapFrom(src => ExchangeTypeNameToReceivingWay((ExchangeTypeName)src.ShippingType)))
               .ForMember(dest => dest.CreateTime, opt => opt.MapFrom(src => src.CreateDateTime))
               .ForMember(dest => dest.ModifyTime, opt => opt.MapFrom(src => src.UpdateDateTime))
               .ForMember(dest => dest.DueDate, opt => opt.MapFrom(src => src.DueDateTime))
               .ForMember(dest => dest.ExpirationDays, opt => opt.MapFrom(src => src.KeepDays))
               .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClientGUID));
            cfg.CreateMap<MallPrize, MallPrizeExtension>()
               .ForMember(dest => dest.Id, opt => opt.Ignore());
            cfg.CreateMap<MallPrizeExtension, MallPrize>();
            cfg.CreateMap<MallPrizeOrderRecord, ExchangeRecord>()
               .ForMember(dest => dest.Id, opt => opt.Ignore())
               .ForMember(dest => dest.GUID, opt => opt.MapFrom(src => src.Id))
               .ForMember(dest => dest.Account, opt => opt.MapFrom(src => src.UserId))
               .ForMember(dest => dest.ContactName, opt => opt.MapFrom(src => src.ShippingInfo.ContactName))
               .ForMember(dest => dest.ContactPhone, opt => opt.MapFrom(src => src.ShippingInfo.ContactPhone))
               .ForMember(dest => dest.PostalCode, opt => opt.MapFrom(src => src.ShippingInfo.PostalCode))
               .ForMember(dest => dest.ContactAddress, opt => opt.MapFrom(src => src.ShippingInfo.ContactAddress))
               .ForMember(dest => dest.ShippingTime, opt => opt.MapFrom(src => src.ShippingInfo.ShippingTime))
               .ForMember(dest => dest.DueDateTime, opt => opt.MapFrom(src => src.DueDate))
               .ForMember(dest => dest.CreateDateTime, opt => opt.MapFrom(src => src.CreateTime))
               .ForMember(dest => dest.UpdateDateTime, opt => opt.MapFrom(src => src.ModifyTime))
               .ForMember(dest => dest.Type, opt => opt.MapFrom(src => ReceivingWayToExchangeTypeName(src.ReceivingWay)))
               .ForMember(dest => dest.PrizeId, opt => opt.Ignore())
               .ForMember(dest => dest.Prize, opt => opt.Ignore());
            cfg.CreateMap<ExchangeRecord, Models.Shipping>()
               .ForMember(dest => dest.Id, opt => opt.Ignore());
            cfg.CreateMap<ExchangeRecord, MallPrizeOrderRecord>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.GUID))
               .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Account))
               .ForMember(dest => dest.DueDate, opt => opt.MapFrom(src => src.DueDateTime))
               .ForMember(dest => dest.CreateTime, opt => opt.MapFrom(src => src.CreateDateTime))
               .ForMember(dest => dest.ModifyTime, opt => opt.MapFrom(src => src.UpdateDateTime))
               .ForMember(dest => dest.ReceivingWay, opt => opt.MapFrom(src => ExchangeTypeNameToReceivingWay((ExchangeTypeName)src.Type)))
               .ForMember(dest => dest.ShippingInfo, opt => opt.MapFrom(src => AutoMapperInstance.ConvertModel<ExchangeRecord, Models.Shipping>(src)))
               .ForMember(dest => dest.PrizeId, opt => opt.Ignore())
               .ForMember(dest => dest.Prize, opt => opt.Ignore());
            cfg.CreateMap<MallPrizeOrderRecord, VirtualExchangeRecord>()
               .ForMember(dest => dest.Id, opt => opt.Ignore())
               .ForMember(dest => dest.GUID, opt => opt.MapFrom(src => src.Id))
               .ForMember(dest => dest.Account, opt => opt.MapFrom(src => src.UserId))
               .ForMember(dest => dest.PrizeId, opt => opt.Ignore())
               .ForMember(dest => dest.DueDateTime, opt => opt.MapFrom(src => src.DueDate))
               .ForMember(dest => dest.CreateDateTime, opt => opt.MapFrom(src => src.CreateTime))
               .ForMember(dest => dest.UpdateDateTime, opt => opt.MapFrom(src => src.ModifyTime))
               .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (src.Status == Models.ExchangeStatusEnum.Prepareing || src.Status == Models.ExchangeStatusEnum.PickUpYouself) ?
                                                                         0 : 1))
               .ForMember(dest => dest.Type, opt => opt.MapFrom(src => VirtualExchangeRecordTypeCode.Mall))
               .ForMember(dest => dest.VirtualPrize, opt => opt.Ignore());
            cfg.CreateMap<VirtualExchangeRecord, MallPrizeOrderRecord>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.GUID))
               .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Account))
               .ForMember(dest => dest.PrizeId, opt => opt.Ignore())
               .ForMember(dest => dest.DueDate, opt => opt.MapFrom(src => src.DueDateTime))
               .ForMember(dest => dest.CreateTime, opt => opt.MapFrom(src => src.CreateDateTime))
               .ForMember(dest => dest.ModifyTime, opt => opt.MapFrom(src => src.UpdateDateTime))
               .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status == 0 ? Models.ExchangeStatusEnum.PickUpYouself : Models.ExchangeStatusEnum.Arrival));
            cfg.CreateMap<MallPrizeOrderRecord, VirtualExchangeRecordDetail>()
               .ForMember(dest => dest.Id, opt => opt.Ignore())
               .ForMember(dest => dest.ContactName, opt => opt.MapFrom(src => src.ShippingInfo.ContactName))
               .ForMember(dest => dest.ContactPhone, opt => opt.MapFrom(src => src.ShippingInfo.ContactPhone))
               .ForMember(dest => dest.PostalCode, opt => opt.MapFrom(src => src.ShippingInfo.PostalCode))
               .ForMember(dest => dest.ContactAddress, opt => opt.MapFrom(src => src.ShippingInfo.ContactAddress))
               .ForMember(dest => dest.ShippingTime, opt => opt.MapFrom(src => src.ShippingInfo.ShippingTime))
               .ForMember(dest => dest.Type, opt => opt.MapFrom(src => ReceivingWayToExchangeTypeName(src.ReceivingWay)));
            cfg.CreateMap<VirtualExchangeRecordDetail, Models.Shipping>()
               .ForMember(dest => dest.Id, opt => opt.Ignore());
            cfg.CreateMap<VirtualExchangeRecordDetail, MallPrizeOrderRecord>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.VirtualExchangeRecord.GUID))
               .ForMember(dest => dest.ReceivingWay, opt => opt.MapFrom(src => ExchangeTypeNameToReceivingWay((ExchangeTypeName)src.Type)))
               .ForMember(dest => dest.ShippingInfo, opt => opt.MapFrom(src => AutoMapperInstance.ConvertModel<VirtualExchangeRecordDetail, Models.Shipping>(src)));
            #endregion //==== End of Model to Entity Framework ====

            #region ==== Model and Request
            cfg.CreateMap<MallCatalogCreateRequest, Models.Mall.MallCatalog>()
               .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
            cfg.CreateMap<MallCatalogEditRequest, Models.Mall.MallCatalog>()
               .ForMember(dest => dest.Parent, opt => opt.Ignore())
               .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
            cfg.CreateMap<PrizeCreateRequest, MallPrize>()
               .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
            cfg.CreateMap<PrizeEditRequest, MallPrize>()
               .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null)); ;
            cfg.CreateMap<MallPrize, PrizeEditRequest>();
            cfg.CreateMap<PrizeExchangeRequest, MallPrizeOrderRecord>()
               .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null)); ;
            cfg.CreateMap<ShippingRequest, Models.Shipping>();
            #endregion //==== End of Model and Request
            #endregion //==== End of Shopping Mall ====
        }).CreateMapper();

        // ===== Temporal Use =====
        private static ExchangeTypeName ReceivingWayToExchangeTypeName(ReceivingWayEnum src)
        {
            return
            src == ReceivingWayEnum.SelfPickUp ?
            ExchangeTypeName.PickUpYouself :
            src == ReceivingWayEnum.Shipping ?
            ExchangeTypeName.Delivery :
            src == ReceivingWayEnum.All ?
            ExchangeTypeName.Both :
            ExchangeTypeName.Both;
        }
        private static ReceivingWayEnum ExchangeTypeNameToReceivingWay(ExchangeTypeName src)
        {
            return
            src == ExchangeTypeName.PickUpYouself ?
            ReceivingWayEnum.SelfPickUp :
            src == ExchangeTypeName.Delivery ?
            ReceivingWayEnum.Shipping :
            src == ExchangeTypeName.Both ?
            ReceivingWayEnum.All :
            ReceivingWayEnum.None;
        }
        // End of ===== Temporal Use =====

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
