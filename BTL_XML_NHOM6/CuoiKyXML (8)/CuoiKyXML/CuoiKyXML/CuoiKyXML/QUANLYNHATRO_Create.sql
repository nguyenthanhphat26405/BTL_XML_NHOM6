-- QUANLYNHATRO_Create.sql
-- Full database creation script for QUANLYNHATRO
-- Generated/added to project by assistant on 2025-11-30

USE master;
GO

-- ============================================
-- XÓA DATABASE NẾU ĐÃ TỒN TẠI
-- ============================================
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'QUANLYNHATRO')
BEGIN
    ALTER DATABASE QUANLYNHATRO SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QUANLYNHATRO;
END
GO

-- ============================================
-- TẠO DATABASE MỚI
-- ============================================
CREATE DATABASE QUANLYNHATRO;
GO

USE QUANLYNHATRO;
GO


/*============================================================
    2. BẢNG NGƯỜI DÙNG
============================================================*/
CREATE TABLE Users (
    UserID INT IDENTITY PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    Password NVARCHAR(200) NOT NULL,
    FullName NVARCHAR(100)
);
GO

INSERT INTO Users VALUES ('admin', 'admin', N'Quản trị viên');
GO


/*============================================================
    3. BẢNG PHÒNG
============================================================*/
CREATE TABLE Rooms (
    RoomID INT IDENTITY PRIMARY KEY,
    RoomCode NVARCHAR(20) UNIQUE NOT NULL,
    Floor INT NOT NULL,
    Status NVARCHAR(30) DEFAULT N'Trống'
);
GO


/*============================================================
    4. BẢNG KHÁCH THUÊ
============================================================*/
CREATE TABLE Customers(
    CustomerID INT IDENTITY PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    BirthYear INT,
    Phone VARCHAR(20),
    CCCD VARCHAR(20),
    Address NVARCHAR(200),
    VehicleType NVARCHAR(50),
    VehiclePlate NVARCHAR(20)
);
GO


/*============================================================
    5. BẢNG PHÒNG – KHÁCH
============================================================*/
CREATE TABLE RoomCustomers(
    RCID INT IDENTITY PRIMARY KEY,
    RoomID INT NOT NULL,
    CustomerID INT NOT NULL,
    DateJoin DATE NOT NULL DEFAULT GETDATE(),
    DateLeave DATE NULL,
    FOREIGN KEY(RoomID) REFERENCES Rooms(RoomID),
    FOREIGN KEY(CustomerID) REFERENCES Customers(CustomerID)
);
GO


/*============================================================
    6. BẢNG HỢP ĐỒNG PHÒNG
============================================================*/
CREATE TABLE Contracts(
    ContractID INT IDENTITY PRIMARY KEY,
    RoomID INT NOT NULL,
    StartDate DATE NOT NULL,
    PriceRoom INT NOT NULL,
    PriceElectric INT NOT NULL,
    PriceWater INT NOT NULL,
    PriceInternet INT NOT NULL,
    PriceCleaning INT NOT NULL,
    FOREIGN KEY(RoomID) REFERENCES Rooms(RoomID)
);
GO


/*============================================================
    7. BẢNG HÓA ĐƠN
============================================================*/
CREATE TABLE Bills (
    BillID INT IDENTITY PRIMARY KEY,
    RoomID INT NOT NULL,
    Month INT NOT NULL,
    Year INT NOT NULL,
    OldElectric INT,
    NewElectric INT,
    OldWater INT,
    NewWater INT,
    PeopleCount INT DEFAULT 0,
    InternetFee INT DEFAULT 0,
    CleaningFee INT DEFAULT 0,
    OtherFee INT DEFAULT 0,
    TotalAmount INT DEFAULT 0,
    DateCreate DATE DEFAULT GETDATE(),
    FOREIGN KEY(RoomID) REFERENCES Rooms(RoomID)
);
GO


/*============================================================
    8. DỮ LIỆU MẪU
============================================================*/
INSERT INTO Rooms(RoomCode, Floor) VALUES
('P101',1),('P102',1),('P103',1),
('P201',2),('P202',2),('P203',2),
('P301',3),('P302',3),('P303',3);
GO

INSERT INTO Customers (FullName, BirthYear, Phone, CCCD, Address, VehicleType, VehiclePlate)
VALUES
(N'Lê Đăng Chiến', 2003, '0333577428', '030203005425', N'Hải Dương', N'AX', N'A14'),
(N'Nguyễn Văn A', 2000, '0123456789', '0123456', N'Hà Nội', N'Xe máy', N'30F1-999.99');
GO

INSERT INTO Contracts (RoomID, StartDate, PriceRoom, PriceElectric, PriceWater, PriceInternet, PriceCleaning)
VALUES
(1, '2024-01-01', 2000000, 3500, 15000, 100000, 30000),
(2, '2024-01-01', 1800000, 3500, 15000, 100000, 30000);
GO


/*============================================================
    9. TRIGGER: Cập nhật trạng thái phòng
============================================================*/
GO
CREATE TRIGGER trg_UpdateRoomStatus
ON RoomCustomers
AFTER INSERT, DELETE
AS
BEGIN
    UPDATE Rooms
    SET Status =
        CASE
            WHEN EXISTS (
                SELECT 1 FROM RoomCustomers rc
                WHERE rc.RoomID = Rooms.RoomID AND rc.DateLeave IS NULL
            )
            THEN N'Đang sử dụng'
            ELSE N'Trống'
        END
    WHERE RoomID IN (
        SELECT RoomID FROM inserted
        UNION
        SELECT RoomID FROM deleted
    );
END
GO


/*============================================================
    10. TRIGGER: Đếm số người trong phòng → Bills.PeopleCount
============================================================*/
GO
CREATE TRIGGER trg_CountPeopleForBill
ON Bills
AFTER INSERT, UPDATE
AS
BEGIN
    UPDATE Bills
    SET PeopleCount =
        (SELECT COUNT(*)
         FROM RoomCustomers rc
         WHERE rc.RoomID = Bills.RoomID AND rc.DateLeave IS NULL)
    WHERE BillID IN (SELECT BillID FROM inserted);
END
GO


/*============================================================
    11. TRIGGER: Tính tổng tiền hóa đơn
============================================================*/
GO
CREATE TRIGGER trg_CalcBillTotal
ON Bills
AFTER INSERT, UPDATE
AS
BEGIN
    UPDATE Bills
    SET TotalAmount =
        (SELECT TOP 1 PriceRoom FROM Contracts c WHERE c.RoomID = Bills.RoomID ORDER BY ContractID DESC)
        +
        ((NewElectric - OldElectric) *
         (SELECT TOP 1 PriceElectric FROM Contracts c WHERE c.RoomID = Bills.RoomID ORDER BY ContractID DESC))
        +
        ((NewWater - OldWater) *
         (SELECT TOP 1 PriceWater FROM Contracts c WHERE c.RoomID = Bills.RoomID ORDER BY ContractID DESC))
        +
        InternetFee + CleaningFee + OtherFee
    WHERE BillID IN (SELECT BillID FROM inserted);
END
GO


/*============================================================
    12. STORED PROCEDURE: Tạo hóa đơn tự động
============================================================*/
GO
CREATE PROCEDURE sp_CreateBill
    @RoomID INT,
    @Month INT,
    @Year INT,
    @OldElectric INT,
    @NewElectric INT,
    @OldWater INT,
    @NewWater INT
AS
BEGIN
    INSERT INTO Bills (RoomID, Month, Year, OldElectric, NewElectric, OldWater, NewWater, InternetFee, CleaningFee)
    VALUES (
        @RoomID, @Month, @Year,
        @OldElectric, @NewElectric,
        @OldWater, @NewWater,
        (SELECT TOP 1 PriceInternet FROM Contracts WHERE RoomID = @RoomID ORDER BY ContractID DESC),
        (SELECT TOP 1 PriceCleaning FROM Contracts WHERE RoomID = @RoomID ORDER BY ContractID DESC)
    );
END
GO


/*============================================================
    13. VIEW: Danh sách hóa đơn đầy đủ
============================================================*/
GO
CREATE VIEW v_BillDetail AS
SELECT 
    b.BillID, r.RoomCode,
    b.Month, b.Year,
    b.OldElectric, b.NewElectric,
    b.OldWater, b.NewWater,
    b.PeopleCount,
    b.TotalAmount,
    b.DateCreate
FROM Bills b
JOIN Rooms r ON b.RoomID = r.RoomID;
GO

/*======================================================================
    KẾT THÚC FULL SOURCE
======================================================================*/
