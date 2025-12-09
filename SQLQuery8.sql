SELECT TOP (1000) [AccountNo]
      ,[Customer_ID]
      ,[Type]
      ,[Balance]
      ,[Status]
  FROM [Bank_System].[dbo].[Account]

SELECT * FROM Account WHERE AccountNo = 999999;
SELECT Balance FROM Account WHERE AccountNo =1002;
