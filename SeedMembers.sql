-- Adds 10 members (each with an Address row) to GymDB.
-- Gender: 1 = Male, 2 = Female
-- JoinDate is filled automatically by the column default (GETDATE()).
-- Runs as one transaction: if any row fails (e.g. duplicate email/phone), nothing is inserted.

USE GymDB;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

INSERT INTO Address (Building, Street, City) VALUES (17, N'Gesr El Suez', N'Heliopolis');
INSERT INTO Members (Name, Email, Phone, DateOfBrith, Gender, AddressId)
VALUES ('Mohamed Fawzy', 'mohamed.fawzy@gmail.com', '01023456701', '2000-05-12', 1, SCOPE_IDENTITY());

INSERT INTO Address (Building, Street, City) VALUES (4, N'El Merghany', N'Heliopolis');
INSERT INTO Members (Name, Email, Phone, DateOfBrith, Gender, AddressId)
VALUES ('Yasmin Sherif', 'yasmin.sherif@gmail.com', '01123456702', '1999-10-03', 2, SCOPE_IDENTITY());

INSERT INTO Address (Building, Street, City) VALUES (56, N'Faisal Street', N'Giza');
INSERT INTO Members (Name, Email, Phone, DateOfBrith, Gender, AddressId)
VALUES ('Mostafa Adel', 'mostafa.adel@gmail.com', '01223456703', '1997-02-25', 1, SCOPE_IDENTITY());

INSERT INTO Address (Building, Street, City) VALUES (9, N'Road 233', N'Maadi');
INSERT INTO Members (Name, Email, Phone, DateOfBrith, Gender, AddressId)
VALUES ('Farah Nabil', 'farah.nabil@gmail.com', '01523456704', '2001-08-19', 2, SCOPE_IDENTITY());

INSERT INTO Address (Building, Street, City) VALUES (31, N'Syria Street', N'Mohandessin');
INSERT INTO Members (Name, Email, Phone, DateOfBrith, Gender, AddressId)
VALUES ('Ali Ramadan', 'ali.ramadan@gmail.com', '01023456705', '1995-12-07', 1, SCOPE_IDENTITY());

INSERT INTO Address (Building, Street, City) VALUES (73, N'Fouad Street', N'Alexandria');
INSERT INTO Members (Name, Email, Phone, DateOfBrith, Gender, AddressId)
VALUES ('Malak Hesham', 'malak.hesham@gmail.com', '01123456706', '2002-03-28', 2, SCOPE_IDENTITY());

INSERT INTO Address (Building, Street, City) VALUES (15, N'El Thawra Street', N'Heliopolis');
INSERT INTO Members (Name, Email, Phone, DateOfBrith, Gender, AddressId)
VALUES ('Hassan Magdy', 'hassan.magdy@gmail.com', '01223456707', '1993-06-14', 1, SCOPE_IDENTITY());

INSERT INTO Address (Building, Street, City) VALUES (88, N'North 90th Street', N'New Cairo');
INSERT INTO Members (Name, Email, Phone, DateOfBrith, Gender, AddressId)
VALUES ('Laila Osama', 'laila.osama@gmail.com', '01523456708', '1998-11-21', 2, SCOPE_IDENTITY());

INSERT INTO Address (Building, Street, City) VALUES (6, N'El Nasr Road', N'Nasr City');
INSERT INTO Members (Name, Email, Phone, DateOfBrith, Gender, AddressId)
VALUES ('Tamer Wael', 'tamer.wael@gmail.com', '01023456709', '1996-01-09', 1, SCOPE_IDENTITY());

INSERT INTO Address (Building, Street, City) VALUES (22, N'26th of July Street', N'Zamalek');
INSERT INTO Members (Name, Email, Phone, DateOfBrith, Gender, AddressId)
VALUES ('Rana Ashraf', 'rana.ashraf@gmail.com', '01123456710', '2003-07-02', 2, SCOPE_IDENTITY());

COMMIT TRANSACTION;

SELECT m.Id, m.Name, m.Email, m.Phone, m.Gender, m.JoinDate, a.Building, a.Street, a.City
FROM Members m
LEFT JOIN Address a ON a.Id = m.AddressId
ORDER BY m.Id;
