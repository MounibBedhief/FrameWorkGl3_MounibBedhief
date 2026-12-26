CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;
ALTER DATABASE CHARACTER SET utf8mb4;

CREATE TABLE `Genres` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` longtext CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_Genres` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `Movies` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `GenreId` int NOT NULL,
    `IsAvailable` tinyint(1) NOT NULL,
    `Version` timestamp(6) NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    CONSTRAINT `PK_Movies` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Movies_Genres_GenreId` FOREIGN KEY (`GenreId`) REFERENCES `Genres` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

INSERT INTO `Genres` (`Id`, `Name`)
VALUES (1, 'Action'),
(2, 'Drame'),
(3, 'Comédie');

INSERT INTO `Movies` (`Id`, `GenreId`, `IsAvailable`, `Name`)
VALUES (1, 1, TRUE, 'Inception'),
(2, 1, TRUE, 'Gladiator'),
(3, 3, TRUE, 'Intouchables');

CREATE INDEX `IX_Movies_GenreId` ON `Movies` (`GenreId`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261225210446_InitialCatalog', '9.0.11');

ALTER TABLE `Genres` MODIFY COLUMN `Name` varchar(60) CHARACTER SET utf8mb4 NOT NULL;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261225211023_GenreNameLength', '9.0.11');

COMMIT;

