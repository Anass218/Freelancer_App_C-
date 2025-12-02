-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1:3307
-- Generation Time: Feb 17, 2025 at 02:18 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `mydb`
--
CREATE DATABASE IF NOT EXISTS `mydb` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE `mydb`;

-- --------------------------------------------------------

--
-- Table structure for table `accesslog`
--

CREATE TABLE `accesslog` (
  `memberId` smallint(5) UNSIGNED NOT NULL,
  `pageUrl` varchar(255) NOT NULL,
  `numVisits` mediumint(9) NOT NULL,
  `lastAccess` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_unicode_ci;

--
-- Dumping data for table `accesslog`
--

INSERT INTO `accesslog` (`memberId`, `pageUrl`, `numVisits`, `lastAccess`) VALUES
(1, 'diary.php', 2, '2024-06-15 05:04:41'),
(3, 'books.php', 2, '2024-06-15 05:04:41'),
(3, 'contact\r\n.php', 1, '2024-06-15 05:04:41'),
(6, 'books.php', 4, '2024-06-15 05:04:41');

-- --------------------------------------------------------

--
-- Table structure for table `fruit`
--

CREATE TABLE `fruit` (
  `id` smallint(5) UNSIGNED NOT NULL,
  `name` varchar(30) NOT NULL,
  `color` varchar(30) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_unicode_ci;

--
-- Dumping data for table `fruit`
--

INSERT INTO `fruit` (`id`, `name`, `color`) VALUES
(1, 'banana', 'yellow'),
(2, 'tangerine', 'orange'),
(3, 'plum', 'purple');

-- --------------------------------------------------------

--
-- Table structure for table `members`
--

CREATE TABLE `members` (
  `id` smallint(5) UNSIGNED NOT NULL,
  `username` varchar(30) CHARACTER SET utf8 COLLATE utf8_bin NOT NULL,
  `password` char(41) NOT NULL,
  `firstName` varchar(30) NOT NULL,
  `lastName` varchar(30) NOT NULL,
  `joinDate` date NOT NULL,
  `gender` enum('m','f') NOT NULL,
  `favoriteGenre` enum('crime','horror','thriller','romance','sciFi','adventure','nonFiction') NOT NULL,
  `emailAddress` varchar(50) NOT NULL,
  `otherInterests` text NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_unicode_ci;

--
-- Dumping data for table `members`
--

INSERT INTO `members` (`id`, `username`, `password`, `firstName`, `lastName`, `joinDate`, `gender`, `favoriteGenre`, `emailAddress`, `otherInterests`) VALUES
(1, 'sparky', '*6C8989366EAF75BB670AD8EA7A7FC1176A95CEF4', 'John', 'Sparks', '2007-11-13', 'm', 'crime', 'jsparks@example.com', 'Football, \r\nfishing and gardening'),
(2, 'mary', '*6C8989366EAF75BB670AD8EA7A7FC1176A95CEF4', 'Mary', 'Newton', '2007-02-06', 'f', 'thriller', 'mary@example.com', 'Writing, hunting and \r\ntravel'),
(3, 'jojo', '*6C8989366EAF75BB670AD8EA7A7FC1176A95CEF4', 'Jo', 'Scrivener', '2006-09-03', 'f', 'romance', 'jscrivener@example.com', 'Genealogy, writing, \r\npainting'),
(4, 'marty', '*6C8989366EAF75BB670AD8EA7A7FC1176A95CEF4', 'Marty', 'Pareene', '2007-01-07', 'm', 'horror', 'marty@example.com', 'Guitar playing, \r\nrock music, clubbing'),
(5, 'nickb', '*6C8989366EAF75BB670AD8EA7A7FC1176A95CEF4', 'Nick', 'Blakeley', '2007-08-19', 'm', 'sciFi', 'nick@example.com', 'Watching movies, \r\ncooking, socializing'),
(6, 'bigbill', '*6C8989366EAF75BB670AD8EA7A7FC1176A95CEF4', 'Bill', 'Swan', '2007-06-11', 'm', 'nonFiction', 'billswan@example.com', 'Tennis, judo, \r\nmusic'),
(7, 'janefield', '*6C8989366EAF75BB670AD8EA7A7FC1176A95CEF4', 'Jane', 'Field', '2006-03-03', 'f', 'crime', 'janefield@example.com', 'Thai cookery, \r\ngardening, traveling');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `accesslog`
--
ALTER TABLE `accesslog`
  ADD PRIMARY KEY (`memberId`,`pageUrl`);

--
-- Indexes for table `fruit`
--
ALTER TABLE `fruit`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `name` (`name`);

--
-- Indexes for table `members`
--
ALTER TABLE `members`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `username` (`username`),
  ADD UNIQUE KEY `emailAddress` (`emailAddress`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `accesslog`
--
ALTER TABLE `accesslog`
  MODIFY `memberId` smallint(5) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT for table `fruit`
--
ALTER TABLE `fruit`
  MODIFY `id` smallint(5) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `members`
--
ALTER TABLE `members`
  MODIFY `id` smallint(5) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
