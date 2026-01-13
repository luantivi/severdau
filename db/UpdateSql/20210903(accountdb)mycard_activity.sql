/*
Navicat MySQL Data Transfer

Source Server         : localhost
Source Server Version : 50628
Source Host           : localhost:3306
Source Database       : accountdb_dl

Target Server Type    : MYSQL
Target Server Version : 50628
File Encoding         : 65001

Date: 2021-09-03 17:51:00
*/

SET FOREIGN_KEY_CHECKS=0;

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
