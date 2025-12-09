CREATE TABLE Account (
    AccountNo INT IDENTITY(1001,1) PRIMARY KEY,
    Customer_ID INT FOREIGN KEY REFERENCES Customer(Customer_ID),
    Type VARCHAR(20),
    Balance DECIMAL(18,2),
    Status VARCHAR(20) DEFAULT 'Active'
);
