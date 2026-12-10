using Cocoma.Member.Entities;



namespace Cocoma.ClawApp.Business.DBBusiness
{
    public class MemberRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, Member.Entities.Member>
    { }

    public class MemberPocketRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, MemberPocket>
    { }

    public class CommTaskRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, CommTask>
    { }

    public class CooperationVendorRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, CooperationVendors>
    { }

    public class ManagerRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, Member.Entities.Manager>
    { }

    public class PrizeRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, Prize>
    { }

    public class PrizeRuleRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, PrizeRule>
    { }

    public class PrizeRuleTypeRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, PrizeRuleType>
    { }

    public class BingoSubjectRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, BingoSubject>
    { }

    public class BallRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, Ball>
    { }

    public class PhotoRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, Picture>
    { }

    public class StorageRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, Storage>
    { }

    public class AccountTypeRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, MemberAccountType>
    { }

    public class ClientTypeRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, ClientType>
    { }

    public class ClientRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, Client>
    { }

    public class CurrencyRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, Currency>
    { }

    public class LvlMapRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, LvlMap>
    { }

    public class PurchaseBallPocketUpperRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities,PurchaseBallPocketUpper>
    { }

    public class TransactionRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, Transaction>
    { }

    public class ClientStatusRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, ClientStatus> { }


    public class DepositTaskRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, DepositTask> { }

    public class APPStatusRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, APPStatus> { }

    public class IniTableRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, IniTable> { }

    public class ClientCategoryRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, ClientCategory> { }

    public class ExchangeAccessRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, ExchangeRecord> { }
    public class VirtualExchangeAccessRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, VirtualExchangeRecord> { }
    public class View_VirtualExchangeAccessRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, View_VirtualExchangeRecord> { }
    public class View_PrizeExchangeRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, View_PrizeRecord> { }


    public class ShippingRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, Shipping> { }

    public class initableRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, IniTable> { }

    public class ExchangeStatusRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, ExchangeStatus> { }

    public class BallPrizeTypeRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, BallPrizeType> { }


    public class ApiExceptionRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, ApiTable> { }

    public class GameStatusRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, GameStatus> { }

    public class LotteryPocketRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, LotteryPocket> { }

    public class LotteryStatusRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, LotteryStatus> { }

    public class DepositTypeRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, DepositType> { }

    public class MemberMessageRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, MemberMessage> { }

    public class ActivityPrizeTitleRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, ActivityPrizeTitle> { }

    public class PaymentTypeRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, PaymentType> { }

    public class APPVersionRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, APPVersion> { }

    public class VirtualPrizeRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, VirtualPrize> { }

    public class VirtualExchangeRecordTypeCodeRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, VirtualExchangeType> { }

    public class BallPocketLogRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, BallPocketLog> { }

    public class ReceiptVerifierLogRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, ReceiptVerifierLog> { }

    public class ScanQRCodeErrorLogRecord : GenericDataAccess<COCOMA_MEMBER_DBEntities, ScanQRCodeErrorLog> { }

}
