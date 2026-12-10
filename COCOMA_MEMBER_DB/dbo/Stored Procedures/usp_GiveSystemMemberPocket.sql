
-- =============================================
-- Author:		Allen
-- Create date: 2017/07/19
-- Description:	用於每日定期補系統贈點給會員
-- =============================================
CREATE PROCEDURE [dbo].[usp_GiveSystemMemberPocket]
AS
	SET XACT_ABORT, NOCOUNT ON;
	DECLARE @StartTranCount int;


	BEGIN TRY
		SELECT @StartTranCount = @@TRANCOUNT
		IF @StartTranCount = 0 BEGIN TRANSACTION;

		DECLARE @MemberAmount int; -- 會員每日系統贈送次數
		SELECT @MemberAmount = Amount FROM [dbo].[IniTable] WHERE Id = 3
		IF @@ROWCOUNT <> 1
		BEGIN
			IF XACT_STATE() <> 0 AND @StartTranCount = 0  ROLLBACK TRAN;
			SET XACT_ABORT, NOCOUNT OFF;
			RETURN ; -- Exit
		END

		Update [dbo].[MemberPocket] set Amount = @MemberAmount WHERE CurrencyId = 1 AND Amount < @MemberAmount AND MemberId IN(SELECT MemberId FROM [dbo].[Member] WHERE [Member].[Status] = 1)


	END TRY
	BEGIN CATCH
	IF XACT_STATE() <> 0 AND @StartTranCount = 0  ROLLBACK TRAN;
	RETURN;
	END CATCH
	Commit Transaction
	SET XACT_ABORT, NOCOUNT OFF;
	RETURN ;