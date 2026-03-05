USE [master]
GO

CREATE DATABASE [DigitalCurrency]
GO

USE [DigitalCurrency]
GO

CREATE TABLE [dbo].[Wallets]
(
	Id	INT PRIMARY KEY IDENTITY (1, 1),
	Holder VARCHAR(50) NOT NULL,
	Balance DECIMAL(18, 0) NOT NULL
);
GO

INSERT INTO [Wallets] (Holder, Balance) VALUES
	( 'Ahmad', 10000 ),
	( 'Reem', 5000 ); 
GO

CREATE PROCEDURE [dbo].[AddWallets] 
(
	@holder VARCHAR(50), 
	@balance DECIMAL(18, 0)
)
AS
BEGIN

INSERT INTO [Wallets] (Holder, Balance)
VALUES (@holder, @balance);

END;
GO

CREATE PROCEDURE [dbo].[GetWallets]
AS
BEGIN

	SELECT * FROM [Wallets];

END;
GO