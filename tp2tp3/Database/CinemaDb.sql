-- CinemaApp schema for MariaDB.
-- Run this once as a MariaDB user allowed to create/use CinemaDb.
-- Both EF Core contexts share this database but keep separate migration histories.

CREATE DATABASE IF NOT EXISTS `CinemaDb`
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE `CinemaDb`;

-- Catalogue context
CREATE TABLE IF NOT EXISTS `Genres` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` longtext CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_Genres` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE IF NOT EXISTS `Movies` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` longtext CHARACTER SET utf8mb4 NOT NULL,
    `GenreId` int NOT NULL DEFAULT 1,
    `IsAvailable` tinyint(1) NOT NULL DEFAULT 1,
    CONSTRAINT `PK_Movies` PRIMARY KEY (`Id`),
    KEY `IX_Movies_GenreId` (`GenreId`),
    CONSTRAINT `FK_Movies_Genres_GenreId` FOREIGN KEY (`GenreId`)
        REFERENCES `Genres` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

INSERT IGNORE INTO `Genres` (`Id`, `Name`) VALUES
    (1, 'Action'),
    (2, 'Drame'),
    (3, 'Comédie');

INSERT IGNORE INTO `Movies` (`Id`, `Name`, `GenreId`, `IsAvailable`) VALUES
    (1, 'Inception', 1, 1),
    (2, 'Gladiator', 1, 1),
    (3, 'Intouchables', 3, 1);

-- Rental context. MovieId is a logical reference into the catalogue context;
-- there is intentionally no cross-context foreign key.
CREATE TABLE IF NOT EXISTS `MembershipTypes` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
    `DiscountPercent` int NOT NULL,
    CONSTRAINT `PK_MembershipTypes` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE IF NOT EXISTS `Customers` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `Email` longtext CHARACTER SET utf8mb4 NULL,
    `MembershipTypeId` int NOT NULL,
    CONSTRAINT `PK_Customers` PRIMARY KEY (`Id`),
    KEY `IX_Customers_MembershipTypeId` (`MembershipTypeId`),
    CONSTRAINT `FK_Customers_MembershipTypes_MembershipTypeId` FOREIGN KEY (`MembershipTypeId`)
        REFERENCES `MembershipTypes` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE IF NOT EXISTS `Rentals` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `MovieId` int NOT NULL,
    `CustomerId` int NOT NULL,
    `RentedAt` datetime(6) NOT NULL,
    CONSTRAINT `PK_Rentals` PRIMARY KEY (`Id`),
    KEY `IX_Rentals_CustomerId` (`CustomerId`),
    CONSTRAINT `FK_Rentals_Customers_CustomerId` FOREIGN KEY (`CustomerId`)
        REFERENCES `Customers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

INSERT IGNORE INTO `MembershipTypes` (`Id`, `Name`, `DiscountPercent`) VALUES
    (1, 'Standard', 0),
    (2, 'Premium', 10),
    (3, 'Gold', 20);

INSERT IGNORE INTO `Customers` (`Id`, `Name`, `Email`, `MembershipTypeId`) VALUES
    (1, 'Amal Ben Salah', 'amal@example.com', 2),
    (2, 'Youssef Trabelsi', 'youssef@example.com', 1);

-- EF migration bookkeeping. Including these entries lets `database update`
-- recognize that this schema has already been created by this script.
CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory_Rental` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory_Rental` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

INSERT IGNORE INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`) VALUES
    ('20261129232830_InitialCreate', '9.0.11'),
    ('20261129232840_SeedGenres', '9.0.11'),
    ('202612060001_CatalogMoviesAndGenres', '9.0.11');

INSERT IGNORE INTO `__EFMigrationsHistory_Rental` (`MigrationId`, `ProductVersion`) VALUES
    ('202612060002_RentalInitialCreate', '9.0.11');
