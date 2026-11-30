CREATE TABLE tblCheckOutCharges (
    ChargeId INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    ReservationId INT FOREIGN KEY REFERENCES tblReservations(ReservationId) NOT NULL UNIQUE,
    FoodTotal DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    TowelQty INT NOT NULL DEFAULT 0 CHECK (TowelQty >= 0),
    TowelTotal DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    OverstayIntervals INT NOT NULL DEFAULT 0 CHECK (OverstayIntervals >= 0),
    OverstayTotal DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    DamageDescription NVARCHAR(255) NULL,
    DamageAmount DECIMAL(10,2) NOT NULL DEFAULT 0.00 CHECK (DamageAmount >= 0),
    AddOnsTotal DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO