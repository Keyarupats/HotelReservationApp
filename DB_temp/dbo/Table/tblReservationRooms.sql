CREATE TABLE tblReservationRooms (
    ReservationRoomId INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    ReservationId INT FOREIGN KEY REFERENCES tblReservations(ReservationId) NOT NULL,
    RoomId INT FOREIGN KEY REFERENCES tblRooms(RoomId) NOT NULL,
    PaxCount INT NOT NULL CHECK (PaxCount IN (2, 4, 6)),
    RatePerNight DECIMAL(10,2) NOT NULL,
    OverstayRatePer30Min DECIMAL(10,2) NOT NULL,
    CONSTRAINT UQ_ReservationRoom UNIQUE (ReservationId, RoomId)
);
GO