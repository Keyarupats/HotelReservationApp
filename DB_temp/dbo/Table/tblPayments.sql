CREATE TABLE tblPayments (
    PaymentId INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    ReservationId INT FOREIGN KEY REFERENCES tblReservations(ReservationId) NOT NULL,
    PaymentType NVARCHAR(20) NOT NULL CHECK (PaymentType IN ('DownPayment', 'CheckIn', 'FullPay', 'CheckOut')),
    PaymentMode NVARCHAR(30) NOT NULL CHECK (PaymentMode IN ('Cash', 'Debit/Credit/E-Wallet')),
    AmountDue DECIMAL(10,2) NOT NULL,
    AmountPaid DECIMAL(10,2) NOT NULL,
    ChangeAmount DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    ReferenceNo NVARCHAR(12) NULL,
    PaidAt DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CK_Payment_Reference CHECK (
        (PaymentMode = 'Cash' AND ReferenceNo IS NULL)
        OR (PaymentMode = 'Debit/Credit/E-Wallet' AND LEN(ReferenceNo) = 12 AND ReferenceNo NOT LIKE '%[^0-9]%')
    )
);
GO