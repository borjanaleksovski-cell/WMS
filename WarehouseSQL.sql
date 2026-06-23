CREATE DATABASE Warehouse;
GO
USE Warehouse;

-- Item Table
CREATE TABLE Item (
    ItemId INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255)
);

-- Barcode Table
CREATE TABLE Barcode (
    BarcodeId INT PRIMARY KEY IDENTITY,
    ItemId INT FOREIGN KEY REFERENCES Item(ItemId),
    Code NVARCHAR(100) NOT NULL
);

-- Warehouse Table
CREATE TABLE Warehouse (
    WarehouseId INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(100),
    Location NVARCHAR(200)
);

-- StorePos Table
CREATE TABLE StorePos (
    StorePosId INT PRIMARY KEY IDENTITY,
    WarehouseId INT FOREIGN KEY REFERENCES Warehouse(WarehouseId),
    Label NVARCHAR(50)
);

-- Transactor Table
CREATE TABLE Transactor (
    TransactorId INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(100),
    Type NVARCHAR(50) -- e.g., Supplier, Customer, Bank
);

-- Invoice Table
CREATE TABLE Invoice (
    InvoiceId INT PRIMARY KEY IDENTITY,
    TransactorId INT FOREIGN KEY REFERENCES Transactor(TransactorId),
    Type NVARCHAR(50), -- e.g., IN, OUT
    InvoiceDate DATE
);

-- InvoiceTrans Table
CREATE TABLE InvoiceTrans (
    InvoiceTransId INT PRIMARY KEY IDENTITY,
    InvoiceId INT FOREIGN KEY REFERENCES Invoice(InvoiceId),
    BarcodeId INT FOREIGN KEY REFERENCES Barcode(BarcodeId),
    Quantity INT,
    StorePosId INT FOREIGN KEY REFERENCES StorePos(StorePosId)
);
