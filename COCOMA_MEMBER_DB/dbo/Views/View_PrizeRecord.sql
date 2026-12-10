CREATE VIEW dbo.View_PrizeRecord
AS
SELECT          NULLIF ([dbo].[View_VirtualExchangeRecord].[Id], '') AS Id,
				ISNULL([dbo].[View_VirtualExchangeRecord].[GUID], '') AS GUID, 
				NULLIF ([dbo].[View_VirtualExchangeRecord].[Account], '') AS Account, 
                NULLIF ([dbo].[View_VirtualExchangeRecord].[PrizeId], '') AS PrizeId, 
				[dbo].[View_VirtualExchangeRecord].[Memo], 
                NULLIF ([dbo].[View_VirtualExchangeRecord].[CreateDateTime], NULL) AS CreateDateTime, 
                [dbo].[View_VirtualExchangeRecord].[UpdateDateTime], 
				[dbo].[View_VirtualExchangeRecord].[DueDateTime], 
                [dbo].[View_VirtualExchangeRecord].[ContactName], 
				[dbo].[View_VirtualExchangeRecord].[ContactPhone], 
                [dbo].[View_VirtualExchangeRecord].[ContactAddress], 
				[dbo].[View_VirtualExchangeRecord].[PostalCode], 
                [dbo].[View_VirtualExchangeRecord].[ShippingId], 
				[dbo].[View_VirtualExchangeRecord].[ShippingNo], 
                [dbo].[View_VirtualExchangeRecord].[ShippingTime], 
				[dbo].[View_VirtualExchangeRecord].[Type], 
                [dbo].[View_VirtualExchangeRecord].[Status],
				[dbo].[View_VirtualExchangeRecord].[IsRecycle],
				[dbo].[View_VirtualExchangeRecord].[ReservationId],
				CAST(1 AS BIT) AS [IsVirtual], 
				VirtualPrize.Name, 
				VirtualPrize.Title, 
				VirtualPrize.[Description], 
                VirtualPrize.ClientGUID,
				ExchangeType.TypeName AS ExchangeTypeName,
				ExchangeStatus.StatusName, 
                PrizeRuleType.TypeName AS PrizeRuleTypeName

FROM              [dbo].[View_VirtualExchangeRecord] JOIN
                  [dbo].[VirtualPrize] ON View_VirtualExchangeRecord.PrizeId = VirtualPrize.Id JOIN
                  ExchangeType ON View_VirtualExchangeRecord.Type = ExchangeType.ExchangeTypeId JOIN
                  ExchangeStatus ON View_VirtualExchangeRecord.Status = ExchangeStatus.ExchangeStatusId JOIN
                  [dbo].[PrizeRule] ON VirtualPrize.PrizeRuleId = PrizeRule.PrizeRuleId JOIN
                  PrizeRuleType ON PrizeRule.RuleTypeId = PrizeRuleType.PrizeRuleTypeId

WHERE          View_VirtualExchangeRecord.GetSource = 0

UNION

SELECT          NULLIF ([dbo].[View_VirtualExchangeRecord].[Id], '') AS Id, 
				ISNULL([dbo].[View_VirtualExchangeRecord].[GUID], '') AS GUID, 
				NULLIF ([dbo].[View_VirtualExchangeRecord].[Account], '') AS Account, 
                NULLIF ([dbo].[View_VirtualExchangeRecord].[PrizeId], '') AS PrizeId, 
				[dbo].[View_VirtualExchangeRecord].[Memo], 
                NULLIF ([dbo].[View_VirtualExchangeRecord].[CreateDateTime], NULL) AS CreateDateTime, 
                [dbo].[View_VirtualExchangeRecord].[UpdateDateTime], 
				[dbo].[View_VirtualExchangeRecord].[DueDateTime], 
                [dbo].[View_VirtualExchangeRecord].[ContactName], 
				[dbo].[View_VirtualExchangeRecord].[ContactPhone], 
                [dbo].[View_VirtualExchangeRecord].[ContactAddress], 
				[dbo].[View_VirtualExchangeRecord].[PostalCode], 
                [dbo].[View_VirtualExchangeRecord].[ShippingId], 
				[dbo].[View_VirtualExchangeRecord].[ShippingNo], 
                [dbo].[View_VirtualExchangeRecord].[ShippingTime], 
				[dbo].[View_VirtualExchangeRecord].[Type], 
                [dbo].[View_VirtualExchangeRecord].[Status], 
				[dbo].[View_VirtualExchangeRecord].[IsRecycle],
				[dbo].[View_VirtualExchangeRecord].[ReservationId],
				CAST(1 AS BIT) AS [IsVirtual], 
				VirtualPrize.Name, 
				VirtualPrize.Title, 
				VirtualPrize.[Description], 
                VirtualPrize.ClientGUID, 
				ExchangeType.TypeName AS ExchangeTypeName, 
				ExchangeStatus.StatusName, 
                VirtualExchangeType.TypeName AS PrizeRuleTypeName

FROM              [dbo].[View_VirtualExchangeRecord] JOIN
                  [dbo].[VirtualPrize] ON View_VirtualExchangeRecord.PrizeId = VirtualPrize.Id JOIN
                  ExchangeType ON View_VirtualExchangeRecord.Type = ExchangeType.ExchangeTypeId JOIN
                  ExchangeStatus ON View_VirtualExchangeRecord.Status = ExchangeStatus.ExchangeStatusId JOIN
                  [dbo].[VirtualExchangeType] ON View_VirtualExchangeRecord.GetSource = VirtualExchangeType.Id

WHERE          View_VirtualExchangeRecord.GetSource != 0

UNION

SELECT          NULLIF ([dbo].[ExchangeRecord].[Id], '') AS Id, 
				ISNULL([dbo].[ExchangeRecord].[GUID], '') AS GUID, 
                NULLIF ([dbo].[ExchangeRecord].[Account], '') AS Account, 
				NULLIF ([dbo].[ExchangeRecord].[PrizeId], '') AS PrizeId, 
                [dbo].[ExchangeRecord].[Memo], 
				NULLIF ([dbo].[ExchangeRecord].[CreateDateTime], NULL) AS CreateDateTime, 
                [dbo].[ExchangeRecord].[UpdateDateTime], 
				[dbo].[ExchangeRecord].[DueDateTime], 
                [dbo].[ExchangeRecord].[ContactName], 
				[dbo].[ExchangeRecord].[ContactPhone], 
                [dbo].[ExchangeRecord].[ContactAddress], 
				[dbo].[ExchangeRecord].[PostalCode], 
				[dbo].[ExchangeRecord].[ShippingId], 
                [dbo].[ExchangeRecord].[ShippingNo], 
				[dbo].[ExchangeRecord].[ShippingTime], 
				[dbo].[ExchangeRecord].[Type], 
                [dbo].[ExchangeRecord].[Status], 
				[dbo].[ExchangeRecord].[IsRecycle],
				[dbo].[ExchangeRecord].[ReservationId],
				CAST(0 AS BIT) AS [IsVirtual],
				Prize.Name, Prize.Title, 
				Prize.[Description], 
				Prize.ClinetGUID AS ClientGUID, 
                ExchangeType.TypeName AS ExchangeTypeName, 
				ExchangeStatus.StatusName, 
                PrizeRuleType.TypeName AS PrizeRuleTypeName

FROM              [dbo].[ExchangeRecord] JOIN
                  [dbo].[Prize] ON ExchangeRecord.PrizeId = Prize.Id JOIN
                  ExchangeType ON ExchangeRecord.Type = ExchangeType.ExchangeTypeId JOIN
                  ExchangeStatus ON ExchangeRecord.Status = ExchangeStatus.ExchangeStatusId JOIN
                  [dbo].[PrizeRule] ON Prize.PrizeRuleId = PrizeRule.PrizeRuleId JOIN
                  PrizeRuleType ON PrizeRule.RuleTypeId = PrizeRuleType.PrizeRuleTypeId
GO
EXECUTE sp_addextendedproperty @name = N'MS_DiagramPaneCount', @value = 1, @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'VIEW', @level1name = N'View_PrizeRecord';


GO
EXECUTE sp_addextendedproperty @name = N'MS_DiagramPane1', @value = N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[4] 4[4] 2[61] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = 0
         Left = 0
      End
      Begin Tables = 
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
      Begin ColumnWidths = 26
         Width = 284
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 11
         Column = 1440
         Alias = 900
         Table = 1365
         Output = 720
         Append = 1400
         NewValue = 1170
         SortType = 1350
         SortOrder = 1410
         GroupBy = 1350
         Filter = 1350
         Or = 1350
         Or = 1350
         Or = 1350
      End
   End
End
', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'VIEW', @level1name = N'View_PrizeRecord';











