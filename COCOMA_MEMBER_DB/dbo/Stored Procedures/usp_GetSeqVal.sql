
/****************************************************************
** Name: [dbo].[usp_GetSeqVal]
** Desc: 取號程式
**

** Parameters:
** Input
** -----------
	@SeqName         nvarchar(50),    序號名稱
	@SeqDate         date,            序號日期
	@IsResetByDate   bit,             序號是否要跟著日期重置
	@Seed            int ,            序號起始值
	@Incr            int = 1,         序號遞增值
	
**
** Output
** -----------
	@NewSeqVal         int                取號成功回傳號碼
	@ErrorCode		   char(4)          取號失敗回傳錯誤代碼
**
** 
** Example
** -----------
** 
USE [COCOMA_MEMBER_DB]
GO

DECLARE	@return_value int,
		@NewSeqVal int,
		@ErrorCode varchar(1)

EXEC	@return_value = [dbo].[usp_GetSeqVal]
		@SeqName = N'ABCD',
		--@SeqDate = NULL,
		--@IsResetByDate = 1,
		--@Seed = 1,
		--@Incr = 1,
		@Range = 10,
		@NewSeqVal = @NewSeqVal OUTPUT,
		@ErrorCode = @ErrorCode OUTPUT

SELECT	@NewSeqVal as N'@NewSeqVal',
		@ErrorCode as N'@ErrorCode'

SELECT	'Return Value' = @return_value

GO


** Auth: Allen
** Date: 2017/05/09
**
*****************************************************************
** Change History
*****************************************************************
** Date:       Author:   Description:
** ----------  -------   ------------------------------------
** 2017/05/09  Allen      初版
*****************************************************************/

CREATE PROCEDURE [dbo].[usp_GetSeqVal] 
  @SeqName NVARCHAR(50),
  @SeqDate DATE = NULL,
  @IsResetByDate BIT = 1,
  @Seed INT = 1,
  @Incr INT = 1,
  @Range INT = 10,
  @NewSeqVal INT OUT,
  @ErrorCode INT OUT,
  @ErrorMessage VARCHAR OUT
AS
BEGIN

  SET NOCOUNT ON;

  SET @ErrorCode = 0;
  SET @ErrorMessage = '';

  DECLARE
    @lock_resource_name NVARCHAR(255),
    @lock_result INT,
    @hasFound BIT = 0,
    @Error INT = 0;

  IF (@Seed IS NULL) BEGIN
    SET @Seed = 1;
  END

  IF (@Incr IS NULL) BEGIN
    SET @Incr = 1;
  END
  
  ---若是序號跟著日期重置, 則日期永遠是 9999/12/31
  IF (@IsResetByDate = 0) BEGIN  
    SET @SeqDate = CONVERT(DATE, '9999/12/31');
  END
  ELSE BEGIN
    ---序號日期不傳, 預設給系統日
    IF (@SeqDate IS NULL) BEGIN    
      SET @SeqDate = CONVERT(DATE, GETDATE());
    END
  END

  
  BEGIN TRY
    BEGIN TRANSACTION;

    SET @lock_resource_name = (@SeqName + '_' + CONVERT(VARCHAR(8), @SeqDate, 112));
    EXEC @lock_result = sp_getapplock @Resource = @lock_resource_name, @LockMode = 'Exclusive';

    IF (@lock_result < 0) BEGIN
      ROLLBACK TRANSACTION;
      SET @NewSeqVal = 0
      SET @Error = -1;
      SET @ErrorCode = 420 -- 無法鎖定同步資源
	  SET @ErrorMessage = '無法鎖定同步資源，請稍後再試';
      SET NOCOUNT OFF;
      RETURN @Error
    END

    IF EXISTS (SELECT 1 FROM [dbo].[ACtSequences] WHERE SeqName = @SeqName AND TheDate = @SeqDate) BEGIN     
      UPDATE [dbo].[ACtSequences] 
         SET @NewSeqVal = CurrVal = CurrVal + ISNULL(@Range, Incr),
             Updater = 'System',
             UpdateDT = GETDATE()
       WHERE SeqName = @SeqName AND TheDate = @SeqDate;
      SET @hasFound = 1;
    END          

    IF (@hasFound = 0) BEGIN  
        SET @NewSeqVal = @Seed
        INSERT INTO [dbo].[ACtSequences] (SeqName, TheDate, Seed, Incr, CurrVal) 
          VALUES (@SeqName, @SeqDate, @Seed, @Incr, @NewSeqVal);    	
    END
    
    COMMIT TRANSACTION;

  END TRY
  BEGIN CATCH
    ROLLBACK TRANSACTION;
    SET @NewSeqVal = 0
    SET @Error = -1;
    SET @ErrorCode = 421 -- 取號錯誤
	SET @ErrorMessage = '取號錯誤'
  END CATCH

  SET NOCOUNT ON;  
  SELECT @Error;
END