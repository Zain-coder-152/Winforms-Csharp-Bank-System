SELECT TOP (1000) [LogID]
      ,[UserName]
      ,[ActionType]
      ,[Description]
      ,[DateTime]
  FROM [Bank_System].[dbo].[AuditLog]

SELECT * FROM AuditLog ORDER BY LogID DESC
