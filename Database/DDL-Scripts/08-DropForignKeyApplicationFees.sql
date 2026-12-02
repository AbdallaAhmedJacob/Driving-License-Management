USE [DVLD_DB]
GO

ALTER TABLE [dbo].[tblApplicationTypes] DROP CONSTRAINT [FK_tblApplicationTypes_tblFees]
GO


ALTER TABLE [dbo].[tblApplicationTypes] ALTER COLUMN ApplicationFees SMALLMONEY
GO
