CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory_Rental` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory_Rental` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;
ALTER DATABASE CHARACTER SET utf8mb4;

CREATE TABLE `MembershipTypes` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
    `DiscountPercent` int NOT NULL,
    CONSTRAINT `PK_MembershipTypes` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `Customers` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `Email` longtext CHARACTER SET utf8mb4 NULL,
    `MembershipTypeId` int NOT NULL,
    CONSTRAINT `PK_Customers` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Customers_MembershipTypes_MembershipTypeId` FOREIGN KEY (`MembershipTypeId`) REFERENCES `MembershipTypes` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `Rentals` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `MovieId` int NOT NULL,
    `CustomerId` int NOT NULL,
    `RentedAt` datetime(6) NOT NULL,
    CONSTRAINT `PK_Rentals` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Rentals_Customers_CustomerId` FOREIGN KEY (`CustomerId`) REFERENCES `Customers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

INSERT INTO `MembershipTypes` (`Id`, `DiscountPercent`, `Name`)
VALUES (1, 0, 'Standard'),
(2, 10, 'Premium'),
(3, 20, 'Gold');

INSERT INTO `Customers` (`Id`, `Email`, `MembershipTypeId`, `Name`)
VALUES (1, 'amal@example.com', 2, 'Amal Ben Salah'),
(2, 'youssef@example.com', 1, 'Youssef Trabelsi');

CREATE INDEX `IX_Customers_MembershipTypeId` ON `Customers` (`MembershipTypeId`);

CREATE INDEX `IX_Rentals_CustomerId` ON `Rentals` (`CustomerId`);

INSERT INTO `__EFMigrationsHistory_Rental` (`MigrationId`, `ProductVersion`)
VALUES ('20261225210457_InitialRental', '9.0.11');

COMMIT;

