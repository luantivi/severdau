/*
 Navicat Premium Data Transfer

 Source Server         : me
 Source Server Type    : MySQL
 Source Server Version : 50651
 Source Host           : localhost:3306
 Source Schema         : account_dl

 Target Server Type    : MySQL
 Target Server Version : 50651
 File Encoding         : 65001

 Date: 07/09/2023 11:09:54
*/

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for account
-- ----------------------------
DROP TABLE IF EXISTS `account`;
CREATE TABLE `account`  (
  `uid` int(10) UNSIGNED NOT NULL AUTO_INCREMENT,
  `id` varchar(48) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '',
  `sdkId` varchar(48) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '',
  `sdkUuid` varchar(48) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT 'default',
  `channelName` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT 'default',
  `deviceId` varchar(128) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '',
  `timeCreated` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `password` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '',
  `isTestAccount` tinyint(1) NULL DEFAULT 0,
  `loginServers` varchar(2048) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '',
  `lastLoginTime` timestamp NOT NULL DEFAULT '2010-01-01 00:00:00',
  `rebated` tinyint(1) NULL DEFAULT 0,
  `rebateTime` timestamp(1) NOT NULL DEFAULT '2020-01-01 00:00:00.0',
  PRIMARY KEY (`uid`) USING BTREE,
  UNIQUE INDEX `u_id`(`id`, `channelName`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 102 CHARACTER SET = utf8 COLLATE = utf8_general_ci ROW_FORMAT = Compact;

-- ----------------------------
-- Table structure for mycard_activity
-- ----------------------------
DROP TABLE IF EXISTS `mycard_activity`;
CREATE TABLE `mycard_activity`  (
  `account` varchar(255) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL,
  `pwd` varchar(255) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL,
  `used` int(11) NOT NULL DEFAULT 0,
  `id` int(11) NULL DEFAULT 0,
  PRIMARY KEY (`account`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8 COLLATE = utf8_general_ci ROW_FORMAT = Compact;

-- ----------------------------
-- Table structure for sensitive_word
-- ----------------------------
DROP TABLE IF EXISTS `sensitive_word`;
CREATE TABLE `sensitive_word`  (
  `content` text CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL
) ENGINE = InnoDB CHARACTER SET = utf8 COLLATE = utf8_general_ci ROW_FORMAT = Compact;

-- ----------------------------
-- Table structure for server_list
-- ----------------------------
DROP TABLE IF EXISTS `server_list`;
CREATE TABLE `server_list`  (
  `id` int(11) NOT NULL,
  `name` varchar(255) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL,
  `openTime` datetime NOT NULL,
  `crossGroup` int(11) NOT NULL,
  `isOpen` tinyint(1) NOT NULL,
  `isNew` tinyint(1) NOT NULL,
  `isLineUp` tinyint(1) NOT NULL,
  `isRecommend` tinyint(1) NOT NULL,
  `isMaintaining` tinyint(1) NOT NULL,
  `registLimit` int(11) NOT NULL,
  `recommendLimit` int(11) NOT NULL DEFAULT 0,
  `registCharacterCount` int(11) NOT NULL DEFAULT 0,
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8 COLLATE = utf8_general_ci ROW_FORMAT = Compact;

-- ----------------------------
-- Table structure for tip_off
-- ----------------------------
DROP TABLE IF EXISTS `tip_off`;
CREATE TABLE `tip_off`  (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `serverId` int(11) NOT NULL DEFAULT 0,
  `uid` int(11) UNSIGNED NOT NULL,
  `name` varchar(64) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '',
  `destUid` int(11) UNSIGNED NOT NULL,
  `destName` varchar(64) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '',
  `type` smallint(5) NOT NULL DEFAULT 0,
  `content` varchar(255) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '',
  `description` varchar(100) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '',
  `time` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `unVoice` smallint(5) NOT NULL DEFAULT 0,
  `freeze` smallint(5) NOT NULL DEFAULT 0,
  `ignoreState` smallint(5) NOT NULL DEFAULT 0,
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `tip_off_serverId_time_type`(`serverId`, `time`, `type`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8 COLLATE = utf8_general_ci ROW_FORMAT = Compact;

-- ----------------------------
-- Table structure for welfare_player
-- ----------------------------
DROP TABLE IF EXISTS `welfare_player`;
CREATE TABLE `welfare_player`  (
  `ServerId` int(11) NOT NULL,
  `Uid` int(11) NOT NULL,
  `WelfareId` int(11) NOT NULL,
  `Name` varchar(255) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT '',
  `LastSend` int(11) NULL DEFAULT 0,
  PRIMARY KEY (`ServerId`, `Uid`, `WelfareId`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8 COLLATE = utf8_general_ci ROW_FORMAT = Compact;

-- ----------------------------
-- Table structure for welfare_stalls
-- ----------------------------
DROP TABLE IF EXISTS `welfare_stalls`;
CREATE TABLE `welfare_stalls`  (
  `Id` int(11) NOT NULL,
  `Name` varchar(255) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL,
  `FirstEmail` int(11) NOT NULL,
  `FixedEmail` int(11) NOT NULL,
  `SendType` int(11) NOT NULL,
  `Day` int(11) NOT NULL,
  `Time` time NOT NULL,
  PRIMARY KEY (`Id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8 COLLATE = utf8_general_ci ROW_FORMAT = Compact;

SET FOREIGN_KEY_CHECKS = 1;
