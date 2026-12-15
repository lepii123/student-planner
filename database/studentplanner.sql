-- MySQL dump 10.13  Distrib 9.1.0, for Win64 (x86_64)
--
-- Host: localhost    Database: studentplanner_predaja
-- ------------------------------------------------------
-- Server version	9.1.0

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `__efmigrationshistory`
--

DROP TABLE IF EXISTS `__efmigrationshistory`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `__efmigrationshistory` (
  `MigrationId` varchar(150) NOT NULL,
  `ProductVersion` varchar(32) NOT NULL,
  PRIMARY KEY (`MigrationId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `__efmigrationshistory`
--

LOCK TABLES `__efmigrationshistory` WRITE;
/*!40000 ALTER TABLE `__efmigrationshistory` DISABLE KEYS */;
INSERT INTO `__efmigrationshistory` VALUES ('20261125230525_Initial','10.0.16'),('20261126220107_AddSemesters','10.0.16'),('20261203214308_AddCourses','10.0.16'),('20261207164902_AddCourseSchedule','10.0.16'),('20261207191049_AddTasks','10.0.16'),('20261209212938_AddCalendarEvents','10.0.16'),('20261211175716_AddAnnouncements','10.0.16'),('20261213210027_AddGoogleCalendarConnections','10.0.16');
/*!40000 ALTER TABLE `__efmigrationshistory` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `announcementcategories`
--

DROP TABLE IF EXISTS `announcementcategories`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `announcementcategories` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Name` varchar(50) NOT NULL,
  `Slug` varchar(60) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `IX_AnnouncementCategories_Name` (`Name`),
  UNIQUE KEY `IX_AnnouncementCategories_Slug` (`Slug`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `announcementcategories`
--

LOCK TABLES `announcementcategories` WRITE;
/*!40000 ALTER TABLE `announcementcategories` DISABLE KEYS */;
INSERT INTO `announcementcategories` VALUES (1,'Obavijesti','obavijesti'),(2,'Savjeti za učenje','savjeti-za-ucenje'),(3,'Rokovi i upisi','rokovi-i-upisi');
/*!40000 ALTER TABLE `announcementcategories` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `announcements`
--

DROP TABLE IF EXISTS `announcements`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `announcements` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `AuthorId` varchar(255) NOT NULL,
  `CategoryId` int NOT NULL,
  `Title` varchar(200) NOT NULL,
  `Slug` varchar(220) NOT NULL,
  `Summary` varchar(300) NOT NULL,
  `Content` text NOT NULL,
  `ImagePath` varchar(100) DEFAULT NULL,
  `Status` varchar(20) NOT NULL,
  `PublishedAtUtc` datetime(6) DEFAULT NULL,
  `CreatedAtUtc` datetime(6) NOT NULL,
  `UpdatedAtUtc` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `IX_Announcements_Slug` (`Slug`),
  KEY `IX_Announcements_AuthorId` (`AuthorId`),
  KEY `IX_Announcements_CategoryId` (`CategoryId`),
  KEY `IX_Announcements_Status_PublishedAtUtc` (`Status`,`PublishedAtUtc`),
  CONSTRAINT `FK_Announcements_AnnouncementCategories_CategoryId` FOREIGN KEY (`CategoryId`) REFERENCES `announcementcategories` (`Id`) ON DELETE RESTRICT,
  CONSTRAINT `FK_Announcements_AspNetUsers_AuthorId` FOREIGN KEY (`AuthorId`) REFERENCES `aspnetusers` (`Id`) ON DELETE RESTRICT
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `announcements`
--

LOCK TABLES `announcements` WRITE;
/*!40000 ALTER TABLE `announcements` DISABLE KEYS */;
INSERT INTO `announcements` VALUES (1,'4b339829-2254-4c0d-943d-6b62c34fb178',1,'Dobro došli u StudentPlanner','dobro-dosli-u-studentplanner','Kratki pregled: kolegiji, rokovi, kalendar i ocjene na jednom mjestu.','Prvo napravi semestar i dodaj kolegije s rasporedom predavanja.\n\nZatim upiši rokove zadataka i ispita. Dashboard ti svaki dan pokazuje što je hitno, koliko je dana do idućeg ispita i kako ti ide ovaj tjedan.',NULL,'Published','2026-12-05 21:31:39.387193','2026-12-05 21:31:39.387193','2026-12-05 21:31:39.387193'),(2,'4b339829-2254-4c0d-943d-6b62c34fb178',2,'Kako rasporediti učenje pred ispitni rok','kako-rasporediti-ucenje-pred-ispitni-rok','Podijeli gradivo na manje dijelove i planiraj ih unaprijed, a ne zadnju večer.','1. Za svaki ispit procijeni koliko sati učenja treba.\n2. Podijeli to na blokove od 1–2 sata i upiši ih kao događaje u kalendar.\n3. Ostavi zadnja dva dana za ponavljanje, ne za novo gradivo.\n\nMali, redoviti koraci gotovo uvijek pobijede jedno veliko učenje u noći prije ispita.',NULL,'Published','2026-12-09 21:31:39.387193','2026-12-09 21:31:39.387193','2026-12-09 21:31:39.387193'),(3,'4b339829-2254-4c0d-943d-6b62c34fb178',3,'Podsjetnik: rokovi za prijavu ispita','podsjetnik-rokovi-za-prijavu-ispita','Ispite prijavi na vrijeme i odmah upiši datum u aplikaciju.','Prijava ispita obično se zatvara nekoliko dana prije samog roka.\n\nKad prijaviš ispit, dodaj ga kao zadatak vrste \"Ispit\" s datumom, pa će se pojaviti u odbrojavanju na dashboardu.',NULL,'Published','2026-12-13 21:31:39.387193','2026-12-13 21:31:39.387193','2026-12-13 21:31:39.387193'),(4,'4b339829-2254-4c0d-943d-6b62c34fb178',2,'Pauze su dio učenja','pauze-su-dio-ucenja','Kratke pauze pomažu da gradivo ostane u glavi.','Nakon 50 minuta učenja napravi pauzu od 10 minuta: ustani, prošeći, popij vode.',NULL,'Draft',NULL,'2026-12-15 21:31:39.387193','2026-12-15 21:31:39.387193');
/*!40000 ALTER TABLE `announcements` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetroleclaims`
--

DROP TABLE IF EXISTS `aspnetroleclaims`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetroleclaims` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `RoleId` varchar(255) NOT NULL,
  `ClaimType` longtext,
  `ClaimValue` longtext,
  PRIMARY KEY (`Id`),
  KEY `IX_AspNetRoleClaims_RoleId` (`RoleId`),
  CONSTRAINT `FK_AspNetRoleClaims_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `aspnetroles` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetroleclaims`
--

LOCK TABLES `aspnetroleclaims` WRITE;
/*!40000 ALTER TABLE `aspnetroleclaims` DISABLE KEYS */;
/*!40000 ALTER TABLE `aspnetroleclaims` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetroles`
--

DROP TABLE IF EXISTS `aspnetroles`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetroles` (
  `Id` varchar(255) NOT NULL,
  `Name` varchar(256) DEFAULT NULL,
  `NormalizedName` varchar(256) DEFAULT NULL,
  `ConcurrencyStamp` longtext,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `RoleNameIndex` (`NormalizedName`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetroles`
--

LOCK TABLES `aspnetroles` WRITE;
/*!40000 ALTER TABLE `aspnetroles` DISABLE KEYS */;
INSERT INTO `aspnetroles` VALUES ('0119bfe1-22fa-45c2-878a-1220eef70306','Urednik','UREDNIK','0119bfe1-22fa-45c2-878a-1220eef70306'),('26e89780-a552-4e40-add2-04bfc665ed84','Admin','ADMIN','26e89780-a552-4e40-add2-04bfc665ed84'),('88644a5e-6e4b-48f8-b898-375083dc6486','Student','STUDENT','88644a5e-6e4b-48f8-b898-375083dc6486');
/*!40000 ALTER TABLE `aspnetroles` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetuserclaims`
--

DROP TABLE IF EXISTS `aspnetuserclaims`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetuserclaims` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `UserId` varchar(255) NOT NULL,
  `ClaimType` longtext,
  `ClaimValue` longtext,
  PRIMARY KEY (`Id`),
  KEY `IX_AspNetUserClaims_UserId` (`UserId`),
  CONSTRAINT `FK_AspNetUserClaims_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetuserclaims`
--

LOCK TABLES `aspnetuserclaims` WRITE;
/*!40000 ALTER TABLE `aspnetuserclaims` DISABLE KEYS */;
/*!40000 ALTER TABLE `aspnetuserclaims` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetuserlogins`
--

DROP TABLE IF EXISTS `aspnetuserlogins`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetuserlogins` (
  `LoginProvider` varchar(255) NOT NULL,
  `ProviderKey` varchar(255) NOT NULL,
  `ProviderDisplayName` longtext,
  `UserId` varchar(255) NOT NULL,
  PRIMARY KEY (`LoginProvider`,`ProviderKey`),
  KEY `IX_AspNetUserLogins_UserId` (`UserId`),
  CONSTRAINT `FK_AspNetUserLogins_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetuserlogins`
--

LOCK TABLES `aspnetuserlogins` WRITE;
/*!40000 ALTER TABLE `aspnetuserlogins` DISABLE KEYS */;
/*!40000 ALTER TABLE `aspnetuserlogins` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetuserroles`
--

DROP TABLE IF EXISTS `aspnetuserroles`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetuserroles` (
  `UserId` varchar(255) NOT NULL,
  `RoleId` varchar(255) NOT NULL,
  PRIMARY KEY (`UserId`,`RoleId`),
  KEY `IX_AspNetUserRoles_RoleId` (`RoleId`),
  CONSTRAINT `FK_AspNetUserRoles_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `aspnetroles` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_AspNetUserRoles_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetuserroles`
--

LOCK TABLES `aspnetuserroles` WRITE;
/*!40000 ALTER TABLE `aspnetuserroles` DISABLE KEYS */;
INSERT INTO `aspnetuserroles` VALUES ('4b339829-2254-4c0d-943d-6b62c34fb178','0119bfe1-22fa-45c2-878a-1220eef70306'),('feca895f-e43e-417e-80bd-3d126ee5c946','26e89780-a552-4e40-add2-04bfc665ed84'),('40ca4edd-fbc9-4aa9-a3a3-436aa87af722','88644a5e-6e4b-48f8-b898-375083dc6486'),('50045fa5-f8f5-4f49-9f25-ee54b9b19942','88644a5e-6e4b-48f8-b898-375083dc6486'),('7b9987f3-3a06-4078-bc61-a6227d37446d','88644a5e-6e4b-48f8-b898-375083dc6486'),('9ba58230-016c-446b-bd71-6021b6bc1af2','88644a5e-6e4b-48f8-b898-375083dc6486'),('a52aad1a-3f6d-4274-8ecc-1a2bf9848898','88644a5e-6e4b-48f8-b898-375083dc6486'),('c988af97-0c00-4816-9a6e-b7308593c4f8','88644a5e-6e4b-48f8-b898-375083dc6486'),('f08ace84-4577-47ac-9239-55650b540a30','88644a5e-6e4b-48f8-b898-375083dc6486');
/*!40000 ALTER TABLE `aspnetuserroles` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetusers`
--

DROP TABLE IF EXISTS `aspnetusers`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetusers` (
  `Id` varchar(255) NOT NULL,
  `DisplayName` varchar(100) NOT NULL,
  `IsActive` tinyint(1) NOT NULL,
  `TimeZoneId` varchar(64) NOT NULL,
  `CreatedAtUtc` datetime(6) NOT NULL,
  `UserName` varchar(256) DEFAULT NULL,
  `NormalizedUserName` varchar(256) DEFAULT NULL,
  `Email` varchar(256) DEFAULT NULL,
  `NormalizedEmail` varchar(256) DEFAULT NULL,
  `EmailConfirmed` tinyint(1) NOT NULL,
  `PasswordHash` longtext,
  `SecurityStamp` longtext,
  `ConcurrencyStamp` longtext,
  `PhoneNumber` longtext,
  `PhoneNumberConfirmed` tinyint(1) NOT NULL,
  `TwoFactorEnabled` tinyint(1) NOT NULL,
  `LockoutEnd` datetime DEFAULT NULL,
  `LockoutEnabled` tinyint(1) NOT NULL,
  `AccessFailedCount` int NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `UserNameIndex` (`NormalizedUserName`),
  KEY `EmailIndex` (`NormalizedEmail`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetusers`
--

LOCK TABLES `aspnetusers` WRITE;
/*!40000 ALTER TABLE `aspnetusers` DISABLE KEYS */;
INSERT INTO `aspnetusers` VALUES ('40ca4edd-fbc9-4aa9-a3a3-436aa87af722','Ivana Babić',1,'Europe/Zagreb','2026-11-04 21:31:36.922945','ivana.babic@studentplanner.hr','IVANA.BABIC@STUDENTPLANNER.HR','ivana.babic@studentplanner.hr','IVANA.BABIC@STUDENTPLANNER.HR',0,NULL,'2HG5FQL6NJ2EVZDDWBIRHZK7PWC6FBQG','5508155e-05d4-4075-8286-2b79c238c6c5',NULL,0,0,NULL,1,0),('4b339829-2254-4c0d-943d-6b62c34fb178','Demo Urednik',1,'Europe/Zagreb','2026-12-15 21:31:36.922945','urednik@studentplanner.hr','UREDNIK@STUDENTPLANNER.HR','urednik@studentplanner.hr','UREDNIK@STUDENTPLANNER.HR',0,'AQAAAAIAAYagAAAAENK9NnPayyyoP2qTyovJOtuUjrY3XLWljIf1fNltOGdbxEn8n+7zylpxyciyDkFglQ==','AGLW6ON7PV3YVXR466NSRKCTKEYUDFG6','e7ee0a52-b486-4178-8f16-005fe304a432',NULL,0,0,NULL,1,0),('50045fa5-f8f5-4f49-9f25-ee54b9b19942','Ivan Novak',0,'Europe/Zagreb','2026-10-01 21:31:36.922945','ivan.novak@studentplanner.hr','IVAN.NOVAK@STUDENTPLANNER.HR','ivan.novak@studentplanner.hr','IVAN.NOVAK@STUDENTPLANNER.HR',0,NULL,'OSQ45RVJFUISIMMLN4JYDQUH3KQ4TSNG','288de9ac-689a-4d0e-bfae-8cfa3b5d4009',NULL,0,0,NULL,1,0),('7b9987f3-3a06-4078-bc61-a6227d37446d','Luka Marić',1,'Europe/Zagreb','2026-11-18 21:31:36.922945','luka.maric@studentplanner.hr','LUKA.MARIC@STUDENTPLANNER.HR','luka.maric@studentplanner.hr','LUKA.MARIC@STUDENTPLANNER.HR',0,NULL,'GPYFYKCOGJAL6CWF3ITM6Z5YHSEU6LYC','8c61f39d-2bf6-452a-9a7d-6b2b1295cc4a',NULL,0,0,NULL,1,0),('9ba58230-016c-446b-bd71-6021b6bc1af2','Marko Kovačević',1,'Europe/Zagreb','2026-10-18 21:31:36.922945','marko.kovacevic@studentplanner.hr','MARKO.KOVACEVIC@STUDENTPLANNER.HR','marko.kovacevic@studentplanner.hr','MARKO.KOVACEVIC@STUDENTPLANNER.HR',0,NULL,'HSH5FRLOOOWSWQQ6UXV2TV3Y5QRMRNXQ','88fbb5ee-2bf7-4cda-b738-511dbd75babe',NULL,0,0,NULL,1,0),('a52aad1a-3f6d-4274-8ecc-1a2bf9848898','Ana Horvat',1,'Europe/Zagreb','2026-10-14 21:31:36.922945','ana.horvat@studentplanner.hr','ANA.HORVAT@STUDENTPLANNER.HR','ana.horvat@studentplanner.hr','ANA.HORVAT@STUDENTPLANNER.HR',0,NULL,'BFHK7OGE2CNI6GWYCV7ND3K5YEILQIHV','73a8a331-4f00-43f8-8776-adad23084ee7',NULL,0,0,NULL,1,0),('c988af97-0c00-4816-9a6e-b7308593c4f8','Demo Student',1,'Europe/Zagreb','2026-12-15 21:31:36.922945','student@studentplanner.hr','STUDENT@STUDENTPLANNER.HR','student@studentplanner.hr','STUDENT@STUDENTPLANNER.HR',0,'AQAAAAIAAYagAAAAEM9qOq+a4e6C26SA0TPrRAxyBvuPsizx3HEm+niEcwTJhTyHRpKoHxyZiFQvrMLlQA==','KQKIBMEHHZN4XBUZMK5OAGMSUVNJ6VND','154e385b-e7d2-42c7-b73f-ee7248d48170',NULL,0,0,NULL,1,0),('f08ace84-4577-47ac-9239-55650b540a30','Petra Jurić',1,'Europe/Zagreb','2026-12-06 21:31:36.922945','petra.juric@studentplanner.hr','PETRA.JURIC@STUDENTPLANNER.HR','petra.juric@studentplanner.hr','PETRA.JURIC@STUDENTPLANNER.HR',0,NULL,'CQPNSYYU3NI6STWOPGJNY2V4JDF4GEYO','afa7ce62-2a81-4581-bfb4-4ad3f6722634',NULL,0,0,NULL,1,0),('feca895f-e43e-417e-80bd-3d126ee5c946','Demo Admin',1,'Europe/Zagreb','2026-12-15 21:31:36.922945','admin@studentplanner.hr','ADMIN@STUDENTPLANNER.HR','admin@studentplanner.hr','ADMIN@STUDENTPLANNER.HR',0,'AQAAAAIAAYagAAAAEJeRNMNLd1Eb6fJsBJJu84jlsnRyzXLhBvU6vzpYFzHDInr4AVrF/hzfvlvZNB+v2A==','PEGFI4TUDX2USDWLKQHXLP3HIPJR7FQO','4d1b533e-717e-4a67-b932-d2bb13ded061',NULL,0,0,NULL,1,0);
/*!40000 ALTER TABLE `aspnetusers` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetusertokens`
--

DROP TABLE IF EXISTS `aspnetusertokens`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetusertokens` (
  `UserId` varchar(255) NOT NULL,
  `LoginProvider` varchar(255) NOT NULL,
  `Name` varchar(255) NOT NULL,
  `Value` longtext,
  PRIMARY KEY (`UserId`,`LoginProvider`,`Name`),
  CONSTRAINT `FK_AspNetUserTokens_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetusertokens`
--

LOCK TABLES `aspnetusertokens` WRITE;
/*!40000 ALTER TABLE `aspnetusertokens` DISABLE KEYS */;
/*!40000 ALTER TABLE `aspnetusertokens` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `calendarevents`
--

DROP TABLE IF EXISTS `calendarevents`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `calendarevents` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `UserId` varchar(255) NOT NULL,
  `CourseId` int DEFAULT NULL,
  `Title` varchar(200) NOT NULL,
  `Description` varchar(2000) DEFAULT NULL,
  `Category` varchar(20) NOT NULL,
  `StartAtUtc` datetime(6) NOT NULL,
  `EndAtUtc` datetime(6) NOT NULL,
  `Location` varchar(100) DEFAULT NULL,
  `CreatedAtUtc` datetime(6) NOT NULL,
  `UpdatedAtUtc` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_CalendarEvents_CourseId` (`CourseId`),
  KEY `IX_CalendarEvents_UserId_StartAtUtc` (`UserId`,`StartAtUtc`),
  CONSTRAINT `FK_CalendarEvents_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_CalendarEvents_Courses_CourseId` FOREIGN KEY (`CourseId`) REFERENCES `courses` (`Id`) ON DELETE SET NULL,
  CONSTRAINT `CK_CalendarEvents_Range` CHECK ((`EndAtUtc` > `StartAtUtc`))
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `calendarevents`
--

LOCK TABLES `calendarevents` WRITE;
/*!40000 ALTER TABLE `calendarevents` DISABLE KEYS */;
INSERT INTO `calendarevents` VALUES (1,'c988af97-0c00-4816-9a6e-b7308593c4f8',NULL,'Trening',NULL,'SportHealth','2026-12-14 18:00:00.000000','2026-12-14 19:30:00.000000','Teretana','2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(2,'c988af97-0c00-4816-9a6e-b7308593c4f8',NULL,'Posao u kafiću',NULL,'Work','2026-12-15 16:00:00.000000','2026-12-15 20:00:00.000000','Caffe bar Centar','2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(3,'c988af97-0c00-4816-9a6e-b7308593c4f8',1,'Učenje za kolokvij iz BP',NULL,'Study','2026-12-16 15:00:00.000000','2026-12-16 17:00:00.000000','Knjižnica','2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(4,'c988af97-0c00-4816-9a6e-b7308593c4f8',NULL,'Trening',NULL,'SportHealth','2026-12-17 18:00:00.000000','2026-12-17 19:30:00.000000','Teretana','2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(5,'c988af97-0c00-4816-9a6e-b7308593c4f8',3,'Konzultacije — projekt',NULL,'University','2026-12-18 11:00:00.000000','2026-12-18 11:30:00.000000','Kabinet 214','2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(6,'c988af97-0c00-4816-9a6e-b7308593c4f8',NULL,'Rođendan — Ana',NULL,'Social','2026-12-19 19:00:00.000000','2026-12-19 22:30:00.000000',NULL,'2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(7,'c988af97-0c00-4816-9a6e-b7308593c4f8',NULL,'Ručak kod bake',NULL,'Family','2026-12-20 12:00:00.000000','2026-12-20 14:00:00.000000',NULL,'2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(8,'c988af97-0c00-4816-9a6e-b7308593c4f8',NULL,'Posao u kafiću',NULL,'Work','2026-12-22 16:00:00.000000','2026-12-22 20:00:00.000000','Caffe bar Centar','2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(9,'c988af97-0c00-4816-9a6e-b7308593c4f8',NULL,'Zubar',NULL,'Personal','2026-12-24 15:30:00.000000','2026-12-24 16:00:00.000000',NULL,'2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(10,'c988af97-0c00-4816-9a6e-b7308593c4f8',NULL,'Vikend na moru',NULL,'Rest','2026-12-26 08:00:00.000000','2026-12-27 17:00:00.000000','Split','2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654');
/*!40000 ALTER TABLE `calendarevents` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `courses`
--

DROP TABLE IF EXISTS `courses`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `courses` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `UserId` varchar(255) NOT NULL,
  `SemesterId` int NOT NULL,
  `Name` varchar(100) NOT NULL,
  `Abbreviation` varchar(10) DEFAULT NULL,
  `Color` varchar(7) NOT NULL,
  `Ects` int NOT NULL,
  `FinalGrade` int DEFAULT NULL,
  `CreatedAtUtc` datetime(6) NOT NULL,
  `UpdatedAtUtc` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_Courses_SemesterId` (`SemesterId`),
  KEY `IX_Courses_UserId_SemesterId` (`UserId`,`SemesterId`),
  CONSTRAINT `FK_Courses_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_Courses_Semesters_SemesterId` FOREIGN KEY (`SemesterId`) REFERENCES `semesters` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `CK_Courses_Ects` CHECK ((`Ects` between 1 and 30)),
  CONSTRAINT `CK_Courses_FinalGrade` CHECK (((`FinalGrade` is null) or (`FinalGrade` between 1 and 5)))
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `courses`
--

LOCK TABLES `courses` WRITE;
/*!40000 ALTER TABLE `courses` DISABLE KEYS */;
INSERT INTO `courses` VALUES (1,'c988af97-0c00-4816-9a6e-b7308593c4f8',2,'Baze podataka','BP','#EC4899',6,NULL,'2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(2,'c988af97-0c00-4816-9a6e-b7308593c4f8',2,'Algoritmi i strukture podataka','ASP','#EAB308',7,NULL,'2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(3,'c988af97-0c00-4816-9a6e-b7308593c4f8',2,'Napredno web programiranje','NWP','#6C5DD3',6,NULL,'2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(4,'c988af97-0c00-4816-9a6e-b7308593c4f8',2,'Operacijski sustavi','OS','#3B82F6',5,NULL,'2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(5,'c988af97-0c00-4816-9a6e-b7308593c4f8',2,'Vjerojatnost i statistika','ViS','#14B8A6',5,NULL,'2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(6,'c988af97-0c00-4816-9a6e-b7308593c4f8',1,'Programiranje 2','P2','#F97316',7,4,'2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(7,'c988af97-0c00-4816-9a6e-b7308593c4f8',1,'Matematika 2','MAT2','#EF4444',7,3,'2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(8,'c988af97-0c00-4816-9a6e-b7308593c4f8',1,'Digitalna logika','DL','#22C55E',5,5,'2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(9,'c988af97-0c00-4816-9a6e-b7308593c4f8',1,'Fizika','FIZ','#14B8A6',6,1,'2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(10,'c988af97-0c00-4816-9a6e-b7308593c4f8',1,'Engleski jezik 2','ENG2','#EAB308',2,NULL,'2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(11,'c988af97-0c00-4816-9a6e-b7308593c4f8',3,'Računalne mreže','RM','#0EA5E9',6,NULL,'2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(12,'c988af97-0c00-4816-9a6e-b7308593c4f8',3,'Programsko inženjerstvo','PI','#64748B',6,NULL,'2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654');
/*!40000 ALTER TABLE `courses` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `coursescheduleslots`
--

DROP TABLE IF EXISTS `coursescheduleslots`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `coursescheduleslots` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `CourseId` int NOT NULL,
  `DayOfWeek` varchar(10) NOT NULL,
  `StartTime` time NOT NULL,
  `EndTime` time NOT NULL,
  `Kind` varchar(10) NOT NULL,
  `Recurrence` varchar(10) NOT NULL,
  `Location` varchar(100) DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_CourseScheduleSlots_CourseId` (`CourseId`),
  CONSTRAINT `FK_CourseScheduleSlots_Courses_CourseId` FOREIGN KEY (`CourseId`) REFERENCES `courses` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `CK_CourseScheduleSlots_Time` CHECK ((`EndTime` > `StartTime`))
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `coursescheduleslots`
--

LOCK TABLES `coursescheduleslots` WRITE;
/*!40000 ALTER TABLE `coursescheduleslots` DISABLE KEYS */;
INSERT INTO `coursescheduleslots` VALUES (1,1,'Monday','08:15:00','09:45:00','Lecture','Weekly','A-101'),(2,1,'Wednesday','10:15:00','11:45:00','Lab','OddWeeks','PC-lab 2'),(3,2,'Tuesday','09:15:00','10:45:00','Lecture','Weekly','B-2'),(4,2,'Thursday','12:15:00','13:45:00','Exercise','Weekly','B-4'),(5,3,'Monday','12:15:00','13:45:00','Lecture','Weekly','A-203'),(6,3,'Friday','08:15:00','10:45:00','Lab','EvenWeeks','PC-lab 1'),(7,4,'Wednesday','14:15:00','15:45:00','Lecture','Weekly','A-101'),(8,4,'Thursday','16:15:00','17:00:00','Seminar','Weekly','C-12'),(9,5,'Tuesday','14:15:00','15:45:00','Lecture','Weekly','B-1'),(10,5,'Friday','11:15:00','12:00:00','Exercise','Weekly','B-3');
/*!40000 ALTER TABLE `coursescheduleslots` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `googlecalendarconnections`
--

DROP TABLE IF EXISTS `googlecalendarconnections`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `googlecalendarconnections` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `UserId` varchar(255) NOT NULL,
  `GoogleEmail` varchar(256) NOT NULL,
  `EncryptedRefreshToken` varchar(2000) NOT NULL,
  `Status` varchar(20) NOT NULL,
  `ConnectedAtUtc` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `IX_GoogleCalendarConnections_UserId` (`UserId`),
  CONSTRAINT `FK_GoogleCalendarConnections_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `googlecalendarconnections`
--

LOCK TABLES `googlecalendarconnections` WRITE;
/*!40000 ALTER TABLE `googlecalendarconnections` DISABLE KEYS */;
/*!40000 ALTER TABLE `googlecalendarconnections` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `semesters`
--

DROP TABLE IF EXISTS `semesters`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `semesters` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `UserId` varchar(255) NOT NULL,
  `Name` varchar(100) NOT NULL,
  `StartDate` date NOT NULL,
  `EndDate` date NOT NULL,
  `CreatedAtUtc` datetime(6) NOT NULL,
  `UpdatedAtUtc` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_Semesters_UserId` (`UserId`),
  CONSTRAINT `FK_Semesters_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `CK_Semesters_EndAfterStart` CHECK ((`EndDate` > `StartDate`))
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `semesters`
--

LOCK TABLES `semesters` WRITE;
/*!40000 ALTER TABLE `semesters` DISABLE KEYS */;
INSERT INTO `semesters` VALUES (1,'c988af97-0c00-4816-9a6e-b7308593c4f8','Ljetni semestar 2025./2026.','2026-06-08','2026-09-27','2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(2,'c988af97-0c00-4816-9a6e-b7308593c4f8','Zimski semestar 2026./2027.','2026-10-12','2027-01-31','2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(3,'c988af97-0c00-4816-9a6e-b7308593c4f8','Ljetni semestar 2026./2027.','2027-02-15','2027-06-06','2026-12-15 21:31:39.057654','2026-12-15 21:31:39.057654');
/*!40000 ALTER TABLE `semesters` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `subtasks`
--

DROP TABLE IF EXISTS `subtasks`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `subtasks` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `TaskItemId` int NOT NULL,
  `Title` varchar(200) NOT NULL,
  `IsDone` tinyint(1) NOT NULL,
  `Order` int NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_Subtasks_TaskItemId` (`TaskItemId`),
  CONSTRAINT `FK_Subtasks_TaskItems_TaskItemId` FOREIGN KEY (`TaskItemId`) REFERENCES `taskitems` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=17 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `subtasks`
--

LOCK TABLES `subtasks` WRITE;
/*!40000 ALTER TABLE `subtasks` DISABLE KEYS */;
INSERT INTO `subtasks` VALUES (1,1,'Napraviti indekse',1,1),(2,1,'Izmjeriti upite',0,2),(3,1,'Predati izvještaj',0,3),(4,3,'Uvod',1,1),(5,3,'Glavni dio',1,2),(6,3,'Zaključak',0,3),(7,3,'Literatura',0,4),(8,7,'Backend: zadaci',1,1),(9,7,'Frontend: popis zadataka',1,2),(10,7,'Detalj zadatka',0,3),(11,7,'Dashboard',0,4),(12,7,'Video demo',0,5),(13,19,'Struktura',1,1),(14,19,'Slike i primjeri',1,2),(15,22,'Upiti 1–5',1,1),(16,22,'Upiti 6–10',1,2);
/*!40000 ALTER TABLE `subtasks` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `taskitems`
--

DROP TABLE IF EXISTS `taskitems`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `taskitems` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `UserId` varchar(255) NOT NULL,
  `CourseId` int DEFAULT NULL,
  `Title` varchar(200) NOT NULL,
  `Description` varchar(2000) DEFAULT NULL,
  `Type` varchar(20) NOT NULL,
  `Priority` varchar(20) NOT NULL,
  `Status` varchar(20) NOT NULL,
  `DueDate` date DEFAULT NULL,
  `DueTime` time DEFAULT NULL,
  `EstimatedMinutes` int DEFAULT NULL,
  `CompletedAtUtc` datetime(6) DEFAULT NULL,
  `CreatedAtUtc` datetime(6) NOT NULL,
  `UpdatedAtUtc` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_TaskItems_CourseId` (`CourseId`),
  KEY `IX_TaskItems_UserId_DueDate` (`UserId`,`DueDate`),
  CONSTRAINT `FK_TaskItems_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_TaskItems_Courses_CourseId` FOREIGN KEY (`CourseId`) REFERENCES `courses` (`Id`) ON DELETE SET NULL,
  CONSTRAINT `CK_TaskItems_DueTime` CHECK (((`DueTime` is null) or (`DueDate` is not null))),
  CONSTRAINT `CK_TaskItems_EstimatedMinutes` CHECK (((`EstimatedMinutes` is null) or (`EstimatedMinutes` between 1 and 10000)))
) ENGINE=InnoDB AUTO_INCREMENT=25 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `taskitems`
--

LOCK TABLES `taskitems` WRITE;
/*!40000 ALTER TABLE `taskitems` DISABLE KEYS */;
INSERT INTO `taskitems` VALUES (1,'c988af97-0c00-4816-9a6e-b7308593c4f8',1,'Laboratorijska vježba 3 — indeksi',NULL,'Assignment','High','Todo','2026-12-12',NULL,120,NULL,'2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(2,'c988af97-0c00-4816-9a6e-b7308593c4f8',2,'Zadaća 4 — grafovi',NULL,'Assignment','Medium','InProgress','2026-12-14','23:59:00',180,NULL,'2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(3,'c988af97-0c00-4816-9a6e-b7308593c4f8',4,'Predaja seminara','Tema: raspoređivanje procesa. Predaja na Moodle.','Seminar','High','InProgress','2026-12-15','12:00:00',90,NULL,'2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(4,'c988af97-0c00-4816-9a6e-b7308593c4f8',5,'Kviz na predavanju',NULL,'Other','Medium','Todo','2026-12-15',NULL,NULL,NULL,'2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(5,'c988af97-0c00-4816-9a6e-b7308593c4f8',1,'Kolokvij — SQL i normalizacija','Gradivo: relacijska algebra, SQL, 1NF–3NF.','Colloquium','Urgent','Todo','2026-12-16','10:00:00',300,NULL,'2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(6,'c988af97-0c00-4816-9a6e-b7308593c4f8',NULL,'Obnoviti studentsku iskaznicu',NULL,'Other','Urgent','Todo',NULL,NULL,NULL,NULL,'2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(7,'c988af97-0c00-4816-9a6e-b7308593c4f8',3,'Projekt — prijava, kalendar i zadaci',NULL,'Project','High','Todo','2026-12-19',NULL,600,NULL,'2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(8,'c988af97-0c00-4816-9a6e-b7308593c4f8',2,'Zadaća 5 — dinamičko programiranje',NULL,'Assignment','Medium','Todo','2026-12-21','23:59:00',150,NULL,'2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(9,'c988af97-0c00-4816-9a6e-b7308593c4f8',1,'Laboratorijska vježba 4 — transakcije',NULL,'Assignment','Medium','Todo','2026-12-24',NULL,NULL,NULL,'2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(10,'c988af97-0c00-4816-9a6e-b7308593c4f8',4,'Kolokvij — procesi i dretve',NULL,'Colloquium','High','Todo','2026-12-27','14:00:00',240,NULL,'2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(11,'c988af97-0c00-4816-9a6e-b7308593c4f8',NULL,'Rok za upis izbornih kolegija',NULL,'Other','Low','Todo','2026-12-25',NULL,NULL,NULL,'2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(12,'c988af97-0c00-4816-9a6e-b7308593c4f8',5,'Ispit — Vjerojatnost i statistika',NULL,'Exam','High','Todo','2027-01-19','09:00:00',900,NULL,'2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(13,'c988af97-0c00-4816-9a6e-b7308593c4f8',1,'Ispit — Baze podataka',NULL,'Exam','High','Todo','2027-01-26','11:00:00',NULL,NULL,'2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(14,'c988af97-0c00-4816-9a6e-b7308593c4f8',3,'Projekt — završna predaja',NULL,'Project','Medium','Todo','2027-02-02',NULL,NULL,NULL,'2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(15,'c988af97-0c00-4816-9a6e-b7308593c4f8',2,'Pročitati poglavlje o B-stablima',NULL,'Other','Low','Todo',NULL,NULL,45,NULL,'2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(16,'c988af97-0c00-4816-9a6e-b7308593c4f8',NULL,'Ponoviti rekurziju',NULL,'Other','Low','Todo',NULL,NULL,NULL,NULL,'2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(17,'c988af97-0c00-4816-9a6e-b7308593c4f8',3,'Prijava teme projekta',NULL,'Other','Medium','Completed','2026-12-15',NULL,NULL,'2026-12-15 21:31:39.057654','2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(18,'c988af97-0c00-4816-9a6e-b7308593c4f8',5,'Zadaci za vježbe — uvjetna vjerojatnost',NULL,'Assignment','Medium','Completed','2026-12-17',NULL,60,'2026-12-14 17:00:00.000000','2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(19,'c988af97-0c00-4816-9a6e-b7308593c4f8',4,'Slajdovi za seminar',NULL,'Seminar','Medium','Completed','2026-12-18',NULL,NULL,'2026-12-14 17:00:00.000000','2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(20,'c988af97-0c00-4816-9a6e-b7308593c4f8',1,'Izvještaj s vježbi — ER model','Predano nakon roka.','Assignment','Medium','Completed','2026-12-11',NULL,90,'2026-12-14 17:00:00.000000','2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(21,'c988af97-0c00-4816-9a6e-b7308593c4f8',2,'Zadaća 3 — sortiranja',NULL,'Assignment','Medium','Completed','2026-12-05',NULL,120,'2026-12-05 17:00:00.000000','2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(22,'c988af97-0c00-4816-9a6e-b7308593c4f8',1,'Laboratorijska vježba 2 — SQL upiti',NULL,'Assignment','Medium','Completed','2026-11-28',NULL,NULL,'2026-11-28 17:00:00.000000','2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(23,'c988af97-0c00-4816-9a6e-b7308593c4f8',4,'Prvi kolokvij — uvod u OS',NULL,'Colloquium','High','Completed','2026-11-24','14:00:00',NULL,'2026-11-24 12:00:00.000000','2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654'),(24,'c988af97-0c00-4816-9a6e-b7308593c4f8',3,'Seminar o web sigurnosti','Otkazano — tema je prebačena u projekt.','Seminar','Low','Cancelled','2026-12-10',NULL,NULL,NULL,'2026-11-15 21:31:39.057654','2026-12-15 21:31:39.057654');
/*!40000 ALTER TABLE `taskitems` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping routines for database 'studentplanner_predaja'
--
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-15 22:33:24
