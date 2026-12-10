-- =============================================
-- Author:		Allen
-- Create date: 2017/07/19
-- Description:	用於每月定期補系統贈點給經銷商與特約商
-- =============================================
CREATE PROCEDURE [dbo].[usp_GiveSystemClientPocket]
AS
	SET XACT_ABORT, NOCOUNT ON;
	DECLARE @StartTranCount int;


	BEGIN TRY
		SELECT @StartTranCount = @@TRANCOUNT
		IF @StartTranCount = 0 BEGIN TRANSACTION;

		DECLARE @DistributorAmount int; -- 經銷商系統贈送次數
		SELECT @DistributorAmount = Amount FROM [dbo].[IniTable] WHERE Id = 0 
		IF @@ROWCOUNT <> 1
		BEGIN
			IF XACT_STATE() <> 0 AND @StartTranCount = 0  ROLLBACK TRAN;
			SET XACT_ABORT, NOCOUNT OFF;
			RETURN ; -- Exit
		END

		Update [dbo].[ClientPocket] set Amount = @DistributorAmount WHERE CurrencyId = 1 AND Amount < @DistributorAmount AND ClientId 
			IN(SELECT ClientId FROM [dbo].[Client] WHERE ClientType = 1)

		DECLARE @CooperationVendorAmount int; -- 特約商系統贈送次數
		SELECT @CooperationVendorAmount = Amount FROM [dbo].[IniTable] WHERE Id = 1 
		IF @@ROWCOUNT <> 1
		BEGIN
			IF XACT_STATE() <> 0 AND @StartTranCount = 0  ROLLBACK TRAN;
			SET XACT_ABORT, NOCOUNT OFF;
			RETURN ; -- Exit
		END

		Update [dbo].[ClientPocket] set Amount = @CooperationVendorAmount WHERE CurrencyId = 1 AND Amount < @CooperationVendorAmount AND ClientId 
			IN(SELECT ClientId FROM [dbo].[Client] WHERE ClientType = 2)



	END TRY
	BEGIN CATCH
	IF XACT_STATE() <> 0 AND @StartTranCount = 0  ROLLBACK TRAN;
	RETURN;
	END CATCH
	Commit Transaction
	SET XACT_ABORT, NOCOUNT OFF;
	RETURN ;