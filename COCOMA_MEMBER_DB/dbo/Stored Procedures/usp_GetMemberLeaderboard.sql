-- =============================================
-- Author:		Michelle
-- Create date: 2018/01/04
-- Description:	每週排行榜產生
-- =============================================
CREATE PROCEDURE [dbo].[usp_GetMemberLeaderboard]
AS
	SET XACT_ABORT, NOCOUNT ON;    
	-- XACT_ABORT 為ON 時，如果 Transact-SQL 陳述式產生執行階段錯誤，就會終止和回復整個交易。
	-- NOCOUNT 爲 ON 時，不返回計數（表示受 Transact-SQL 語句影響的行數），將不給用戶端發送存儲過程中的每個語句的 DONE_IN_PROC 資訊，@@ROWCOUNT依然會改變
	DECLARE @StartTranCount int;
	-- DECLARE @local_variabl 宣告變數

	BEGIN TRY
		SELECT @StartTranCount = @@TRANCOUNT
		IF @StartTranCount = 0 BEGIN TRANSACTION; -- BEGIN TRANSACTION : @@TRANCOUNT 加一

		-- *遊玩最多次排行榜* Type:0 --
		Create Table #TaskPlayNum(MemberAccount int NOT NULL,PlayNum int NOT NULL) 
		INSERT INTO #TaskPlayNum (MemberAccount,PlayNum)
		  SELECT TOP (20)MemberAccount,count(*)
		  FROM [dbo].[CommTask] 
		  WHERE  Status = 1 AND MemberAccount != '14084066195'
		  GROUP BY MemberAccount
		  HAVING count(*)>1
		  ORDER BY count(*) desc
		  
		    IF @@ROWCOUNT = 0 -- @@ROWCOUNT 傳回受到前一個陳述式所影響的資料列數
				BEGIN
				IF XACT_STATE() <> 0 AND @StartTranCount = 0  ROLLBACK TRAN; -- ROLLBACK TRAN : @@TRANCOUNT 歸零
				SET XACT_ABORT, NOCOUNT OFF;
				RETURN ; -- Exit
				 --SELECT 'Dont find anything'
		 	END

        DECLARE @PlayType int; -- LeaderboardType值
		SELECT @PlayType = Id FROM [dbo].[LeaderboardType] WHERE TypeName = N'遊玩最多次' 

		INSERT INTO Leaderboard (Type,Periods,Ranking,Account,Value,Process,CreateDateTime) --將結果寫入排行榜資料表中（需注意Type值）
		SELECT
		   @PlayType as Type,
		   LEFT(convert(varchar, getdate(), 112), 6)+RIGHT(REPLICATE('0', 8) + CAST(DATEPART(wk,SYSDATETIME()) as NVARCHAR), 2) as Periods,
		   ROW_NUMBER() OVER (ORDER BY PlayNum desc) as Ranking,
		   RIGHT(REPLICATE('0', 10) + Cast(MemberAccount as varchar),10)  as Account,
		   PlayNum as Value,
		   NULL as Process,
		   SYSDATETIME() as CreateDateTime
		FROM #TaskPlayNum

		BEGIN TRY DROP TABLE #TaskPlayNum END TRY BEGIN CATCH END CATCH --刪除暫存資料表
		
		-- *夾中最多次排行榜* Type:1 --
		Create Table #TaskSuccess(MemberAccount int NOT NULL,SuccessNum int NOT NULL) 
		INSERT INTO #TaskSuccess (MemberAccount,SuccessNum)
		SELECT TOP (20)[MemberAccount],count(*)
		  FROM [dbo].[CommTask] 
		  WHERE  Status = 1 and Result != 0  AND MemberAccount != '14084066195'
		  GROUP BY MemberAccount
		  HAVING count(*)>1
		  ORDER BY count(*) DESC
		  
		    IF @@ROWCOUNT = 0 -- @@ROWCOUNT 傳回受到前一個陳述式所影響的資料列數
				BEGIN
				IF XACT_STATE() <> 0 AND @StartTranCount = 0  ROLLBACK TRAN; -- ROLLBACK TRAN : @@TRANCOUNT 歸零
				SET XACT_ABORT, NOCOUNT OFF;
				RETURN ; -- Exit
				 --SELECT 'Dont find anything'
		 	END
		    
		Create Table #TaskNum(MemberAccount int NOT NULL,PlayNum int NOT NULL) 
		INSERT INTO #TaskNum (MemberAccount,PlayNum)
		  SELECT TOP (50)MemberAccount,count(*)
		  FROM [dbo].[CommTask] 
		  WHERE  Status = 1 AND MemberAccount != '14084066195'
		  GROUP BY MemberAccount
		  HAVING count(*)>1
		  ORDER BY count(*) desc
		  
		    IF @@ROWCOUNT = 0 -- @@ROWCOUNT 傳回受到前一個陳述式所影響的資料列數
				BEGIN
				IF XACT_STATE() <> 0 AND @StartTranCount = 0  ROLLBACK TRAN; -- ROLLBACK TRAN : @@TRANCOUNT 歸零
				SET XACT_ABORT, NOCOUNT OFF;
				RETURN ; -- Exit
				 --SELECT 'Dont find anything'
		 	END

		DECLARE @SuccessType int; -- LeaderboardType值
		SELECT @SuccessType = Id FROM [dbo].[LeaderboardType] WHERE TypeName = N'夾中最多次' 

		INSERT INTO Leaderboard (Type,Periods,Ranking,Account,Value,Process,CreateDateTime) --將結果寫入排行榜資料表中（需注意Type值）
		SELECT
		   @SuccessType as Type,
		   LEFT(convert(varchar, getdate(), 112), 6)+RIGHT(REPLICATE('0', 8) + CAST(DATEPART(wk,SYSDATETIME()) as NVARCHAR), 2) as Periods,
		   ROW_NUMBER() OVER (ORDER BY round(cast(SuccessNum as float) /cast(PlayNum as float)  * 100,2) desc) as Ranking,
		   RIGHT(REPLICATE('0', 10) + Cast(#TaskNum.MemberAccount as varchar),10)  as Account,
		   round(cast(SuccessNum as float) /cast(PlayNum as float)  * 100,2) as Value,
		   cast(SuccessNum as varchar)+'/'+ cast(PlayNum as varchar) as Process,
		   SYSDATETIME() as CreateDateTime
		FROM #TaskSuccess JOIN #TaskNum ON #TaskNum.MemberAccount=#TaskSuccess.MemberAccount 

		Begin Try drop table #TaskNum End Try Begin Catch End Catch --刪除暫存資料表
		Begin Try drop table #TaskSuccess End Try Begin Catch End Catch --刪除暫存資料表
		
		-- *領獎最多次排行榜* Type:2 --
		Create Table #TaskExchangeTime(Account nvarchar(50) NOT NULL,ExchangeNum int NOT NULL) 
		INSERT INTO #TaskExchangeTime (Account,ExchangeNum)
		SELECT TOP (20)Account,count(*)
			FROM [dbo].[ExchangeRecord]
			WHERE  ContactName IS NOT NULL and ContactPhone IS NOT NULL  AND Account != '14084066195' --排除未填寫資料的人
			GROUP BY Account
			HAVING count(*)>1
			ORDER BY count(*) desc

			IF @@ROWCOUNT = 0 -- @@ROWCOUNT 傳回受到前一個陳述式所影響的資料列數
			BEGIN
				IF XACT_STATE() <> 0 AND @StartTranCount = 0  ROLLBACK TRAN; -- ROLLBACK TRAN : @@TRANCOUNT 歸零
				SET XACT_ABORT, NOCOUNT OFF;
				RETURN ; -- Exit
				 --SELECT 'Dont find anything'
			END

		DECLARE @ExchangeType int; -- LeaderboardType值
		SELECT @ExchangeType = Id FROM [dbo].[LeaderboardType] WHERE TypeName = N'領獎最多次' 

		INSERT INTO Leaderboard (Type,Periods,Ranking,Account,Value,Process,CreateDateTime) --將結果寫入排行榜資料表中（需注意Type值）
		SELECT
			@ExchangeType as Type,
			LEFT(convert(varchar, getdate(), 112), 6)+RIGHT(REPLICATE('0', 8) + CAST(DATEPART(wk,SYSDATETIME()) as NVARCHAR), 2) as Periods,
			ROW_NUMBER() OVER (ORDER BY ExchangeNum desc) as Ranking,
			Account as Account,
			ExchangeNum as Value,
			NULL as Process,
			SYSDATETIME() as CreateDateTime
		FROM #TaskExchangeTime 

		BEGIN TRY DROP TABLE #TaskExchangeTime END TRY BEGIN CATCH END CATCH --刪除暫存資料表
			
		-- *失敗最多次排行榜* Type:3 --
		Create Table #TaskFailTime(Account nvarchar(50) NOT NULL,FailNum int NOT NULL) 
		INSERT INTO #TaskFailTime (Account,FailNum)
		SELECT TOP (20) MemberAccount as Account,count(*)
			FROM [dbo].[CommTask] 
			WHERE  Status = 1 and Result = 0  AND MemberAccount != '14084066195'--找出未夾中的紀錄
			GROUP BY MemberAccount
			HAVING count(*)>1
			ORDER BY count(*) DESC

			IF @@ROWCOUNT = 0 -- @@ROWCOUNT 傳回受到前一個陳述式所影響的資料列數
			BEGIN
				IF XACT_STATE() <> 0 AND @StartTranCount = 0  ROLLBACK TRAN; -- ROLLBACK TRAN : @@TRANCOUNT 歸零
				SET XACT_ABORT, NOCOUNT OFF;
				RETURN ; -- Exit
				--SELECT 'Dont find anything'
			END

		DECLARE @FailType int; -- LeaderboardType值
		SELECT @FailType = Id FROM [dbo].[LeaderboardType] WHERE TypeName = N'失敗最多次' 

		INSERT INTO Leaderboard (Type,Periods,Ranking,Account,Value,Process,CreateDateTime) --將結果寫入排行榜資料表中（需注意Type值）
		SELECT
			@FailType as Type,
			LEFT(convert(varchar, getdate(), 112), 6)+RIGHT(REPLICATE('0', 8) + CAST(DATEPART(wk,SYSDATETIME()) as NVARCHAR), 2) as Periods,
			ROW_NUMBER() OVER (ORDER BY FailNum desc) as Ranking,
			Account as Account,
			FailNum as Value,
			NULL as Process,
			SYSDATETIME() as CreateDateTime
		FROM #TaskFailTime 

		BEGIN TRY DROP TABLE #TaskFailTime END TRY BEGIN CATCH END CATCH --刪除暫存資料表

		-- *課金最多排行榜* Type:4 --
		Create Table #TaskPurchaseTime(Account nvarchar(50) NOT NULL,Amount int NOT NULL) 
		INSERT INTO #TaskPurchaseTime (Account,Amount)
		SELECT TOP (20) A1.MemberAccount as Account,
		SUM (CASE WHEN A1.ProductId = A3.ProductId THEN A2.PocketAmount*30
		ELSE A2.PocketAmount END) as Amount
		FROM [dbo].[MascotProductLog] A1 
		JOIN [dbo].[MascotProduct] A2
		ON A1.ProductId = A2.ProductId
		LEFT OUTER JOIN [dbo].[VIPPackInfo] A3
		ON  A1.ProductId = A3.ProductId
		WHERE  A1.MemberAccount != '14084066195'
		GROUP BY A1.MemberAccount
		HAVING SUM (A2.PocketAmount) > 1
		ORDER BY SUM (A2.PocketAmount) DESC

			IF @@ROWCOUNT = 0 -- @@ROWCOUNT 傳回受到前一個陳述式所影響的資料列數
			BEGIN
				IF XACT_STATE() <> 0 AND @StartTranCount = 0  ROLLBACK TRAN; -- ROLLBACK TRAN : @@TRANCOUNT 歸零
				SET XACT_ABORT, NOCOUNT OFF;
				RETURN ; -- Exit
				--SELECT 'Dont find anything'
			END

		DECLARE @PurchaseType int; -- LeaderboardType值
		SELECT @PurchaseType = Id FROM [dbo].[LeaderboardType] WHERE TypeName = N'課金最多錢' 

		INSERT INTO Leaderboard (Type,Periods,Ranking,Account,Value,Process,CreateDateTime) --將結果寫入排行榜資料表中（需注意Type值）
		SELECT
			@PurchaseType as Type,
			LEFT(convert(varchar, getdate(), 112), 6)+RIGHT(REPLICATE('0', 8) + CAST(DATEPART(wk,SYSDATETIME()) as NVARCHAR), 2) as Periods,
			ROW_NUMBER() OVER (ORDER BY Amount desc) as Ranking,
			Account as Account,
			Amount as Value,
			NULL as Process,
			SYSDATETIME() as CreateDateTime
		FROM #TaskPurchaseTime 

		BEGIN TRY DROP TABLE #TaskPurchaseTime END TRY BEGIN CATCH END CATCH --刪除暫存資料表

	END TRY
	BEGIN CATCH
	IF XACT_STATE() <> 0 AND @StartTranCount = 0  ROLLBACK TRAN; -- ROLLBACK TRAN : @@TRANCOUNT 歸零
	RETURN; -- Exit
	END CATCH
	Commit Transaction -- Commit Transaction : @@TRANCOUNT 減一
	SET XACT_ABORT, NOCOUNT OFF;
	RETURN ; -- Exit