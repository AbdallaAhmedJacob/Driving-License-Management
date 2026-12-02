USE [DVLD_DB]
GO

INSERT INTO [dbo].[tblApplicationTypes]
           ([ApplicationTypeTitle]
           ,[ApplicationFees])
     VALUES
           ('New Local Driving license Service', 15),
		   ('Renew Driving license Service', 5),
		   ('Replacement for a lost Driving license', 10),
		   ('Replacement for a Damaged Driving license', 5),
		   ('Replace Detained Driving license', 15),
		   ('New International license', 51),
		   ('Retake Test', 5)
GO

SELECT * FROM tblApplicationTypes
go
