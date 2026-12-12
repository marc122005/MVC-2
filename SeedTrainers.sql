-- Adds 10 trainers (each with an Address row) to GymDB.
-- Gender:     1 = Male, 2 = Female
-- Speciality: 1 strengthTraining, 2 cardio, 3 yoga, 4 pilates, 5 martialArts,
--             6 dance, 7 functionalTraining, 8 CrossFit
-- HireDate is filled automatically by the column default (GETDATE()).
-- Runs as one transaction: if any row fails (e.g. duplicate email/phone), nothing is inserted.

USE GymDB;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

INSERT INTO Address (Building, Street, City) VALUES (12, N'Tahrir Street', N'Cairo');
INSERT INTO Trainers (Name, Email, Phone, DateOfBrith, Gender, Speciality, AddressId)
VALUES ('Ahmed Hassan', 'ahmed.hassan@gmail.com', '01012345601', '1990-03-14', 1, 1, SCOPE_IDENTITY());

INSERT INTO Address (Building, Street, City) VALUES (45, N'Abbas El Akkad', N'Nasr City');
INSERT INTO Trainers (Name, Email, Phone, DateOfBrith, Gender, Speciality, AddressId)
VALUES ('Mona Adel', 'mona.adel@gmail.com', '01112345602', '1994-07-22', 2, 3, SCOPE_IDENTITY());

INSERT INTO Address (Building, Street, City) VALUES (8, N'Gameat El Dewal', N'Giza');
INSERT INTO Trainers (Name, Email, Phone, DateOfBrith, Gender, Speciality, AddressId)
VALUES ('Omar Khaled', 'omar.khaled@gmail.com', '01212345603', '1988-11-05', 1, 8, SCOPE_IDENTITY());

INSERT INTO Address (Building, Street, City) VALUES (101, N'Road 9', N'Maadi');
INSERT INTO Trainers (Name, Email, Phone, DateOfBrith, Gender, Speciality, AddressId)
VALUES ('Sara Mahmoud', 'sara.mahmoud@gmail.com', '01512345604', '1996-01-30', 2, 4, SCOPE_IDENTITY());

INSERT INTO Address (Building, Street, City) VALUES (23, N'El Horreya Road', N'Alexandria');
INSERT INTO Trainers (Name, Email, Phone, DateOfBrith, Gender, Speciality, AddressId)
VALUES ('Youssef Ali', 'youssef.ali@gmail.com', '01012345605', '1992-09-18', 1, 5, SCOPE_IDENTITY());

INSERT INTO Address (Building, Street, City) VALUES (5, N'Makram Ebeid', N'Nasr City');
INSERT INTO Trainers (Name, Email, Phone, DateOfBrith, Gender, Speciality, AddressId)
VALUES ('Nour Ibrahim', 'nour.ibrahim@gmail.com', '01112345606', '1998-04-09', 2, 6, SCOPE_IDENTITY());

INSERT INTO Address (Building, Street, City) VALUES (67, N'Shooting Club Street', N'Dokki');
INSERT INTO Trainers (Name, Email, Phone, DateOfBrith, Gender, Speciality, AddressId)
VALUES ('Karim Mostafa', 'karim.mostafa@gmail.com', '01212345607', '1991-12-01', 1, 7, SCOPE_IDENTITY());

INSERT INTO Address (Building, Street, City) VALUES (14, N'Corniche El Nil', N'Zamalek');
INSERT INTO Trainers (Name, Email, Phone, DateOfBrith, Gender, Speciality, AddressId)
VALUES ('Salma Tarek', 'salma.tarek@gmail.com', '01512345608', '1995-06-27', 2, 2, SCOPE_IDENTITY());

INSERT INTO Address (Building, Street, City) VALUES (39, N'90th Street', N'New Cairo');
INSERT INTO Trainers (Name, Email, Phone, DateOfBrith, Gender, Speciality, AddressId)
VALUES ('Mahmoud Samir', 'mahmoud.samir@gmail.com', '01012345609', '1987-08-15', 1, 1, SCOPE_IDENTITY());

INSERT INTO Address (Building, Street, City) VALUES (2, N'Mostafa El Nahas', N'Nasr City');
INSERT INTO Trainers (Name, Email, Phone, DateOfBrith, Gender, Speciality, AddressId)
VALUES ('Hana Fathy', 'hana.fathy@gmail.com', '01112345610', '1997-02-11', 2, 3, SCOPE_IDENTITY());

COMMIT TRANSACTION;

SELECT t.Id, t.Name, t.Email, t.Phone, t.Speciality, t.HireDate, a.Building, a.Street, a.City
FROM Trainers t
LEFT JOIN Address a ON a.Id = t.AddressId
ORDER BY t.Id;
