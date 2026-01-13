/*
Navicat MySQL Data Transfer

Source Server         : localhost
Source Server Version : 50628
Source Host           : localhost:3306
Source Database       : accountdb_dl

Target Server Type    : MYSQL
Target Server Version : 50628
File Encoding         : 65001

Date: 2021-09-24 18:38:04
*/

SET FOREIGN_KEY_CHECKS=0;

-- ----------------------------
-- Table structure for account
-- ----------------------------
DROP TABLE IF EXISTS `account`;
CREATE TABLE `account` (
  `uid` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `id` varchar(48) NOT NULL DEFAULT '',
  `sdkId` varchar(48) NOT NULL DEFAULT '',
  `sdkUuid` varchar(48) NOT NULL DEFAULT 'default',
  `channelName` varchar(32) NOT NULL DEFAULT 'default',
  `deviceId` varchar(128) NOT NULL DEFAULT '',
  `timeCreated` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `password` varchar(32) NOT NULL DEFAULT '',
  `isTestAccount` tinyint(1) DEFAULT '0',
  `loginServers` varchar(2048) NOT NULL DEFAULT '',
  `lastLoginTime` timestamp NOT NULL DEFAULT '2010-01-01 00:00:00',
  `rebated` tinyint(1) DEFAULT '0',
  `rebateTime` timestamp(1) NOT NULL DEFAULT '2020-01-01 00:00:00.0',
  PRIMARY KEY (`uid`),
  UNIQUE KEY `u_id` (`id`,`channelName`)
) ENGINE=InnoDB AUTO_INCREMENT=96 DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for mycard_activity
-- ----------------------------
DROP TABLE IF EXISTS `mycard_activity`;
CREATE TABLE `mycard_activity` (
  `account` varchar(255) NOT NULL,
  `pwd` varchar(255) NOT NULL,
  `used` int(11) NOT NULL DEFAULT '0',
  `id` int(11) DEFAULT '0',
  PRIMARY KEY (`account`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for sensitive_word
-- ----------------------------
DROP TABLE IF EXISTS `sensitive_word`;
CREATE TABLE `sensitive_word` (
  `content` text NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for server_list
-- ----------------------------
DROP TABLE IF EXISTS `server_list`;
CREATE TABLE `server_list` (
  `id` int(11) NOT NULL,
  `name` varchar(255) DEFAULT NULL,
  `openTime` datetime NOT NULL,
  `crossGroup` int(11) NOT NULL,
  `isOpen` tinyint(1) NOT NULL,
  `isNew` tinyint(1) NOT NULL,
  `isLineUp` tinyint(1) NOT NULL,
  `isRecommend` tinyint(1) NOT NULL,
  `isMaintaining` tinyint(1) NOT NULL,
  `registLimit` int(11) NOT NULL,
  `recommendLimit` int(11) NOT NULL DEFAULT '0',
  `registCharacterCount` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for tip_off
-- ----------------------------
DROP TABLE IF EXISTS `tip_off`;
CREATE TABLE `tip_off` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `serverId` int(11) NOT NULL DEFAULT '0',
  `uid` int(11) unsigned NOT NULL,
  `name` varchar(64) NOT NULL DEFAULT '',
  `destUid` int(11) unsigned NOT NULL,
  `destName` varchar(64) NOT NULL DEFAULT '',
  `type` smallint(5) NOT NULL DEFAULT '0',
  `content` varchar(255) NOT NULL DEFAULT '',
  `description` varchar(100) NOT NULL DEFAULT '',
  `time` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `unVoice` smallint(5) NOT NULL DEFAULT '0',
  `freeze` smallint(5) NOT NULL DEFAULT '0',
  `ignoreState` smallint(5) NOT NULL DEFAULT '0',
  PRIMARY KEY (`id`),
  KEY `tip_off_serverId_time_type` (`serverId`,`time`,`type`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for welfare_player
-- ----------------------------
DROP TABLE IF EXISTS `welfare_player`;
CREATE TABLE `welfare_player` (
  `ServerId` int(11) NOT NULL,
  `Uid` int(11) NOT NULL,
  `WelfareId` int(11) NOT NULL,
  `Name` varchar(255) DEFAULT '',
  `LastSend` int(11) DEFAULT '0',
  PRIMARY KEY (`ServerId`,`Uid`,`WelfareId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for welfare_stalls
-- ----------------------------
DROP TABLE IF EXISTS `welfare_stalls`;
CREATE TABLE `welfare_stalls` (
  `Id` int(11) NOT NULL,
  `Name` varchar(255) DEFAULT NULL,
  `FirstEmail` int(11) NOT NULL,
  `FixedEmail` int(11) NOT NULL,
  `SendType` int(11) NOT NULL,
  `Day` int(11) NOT NULL,
  `Time` time NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
