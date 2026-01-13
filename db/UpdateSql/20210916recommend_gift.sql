/*
Navicat MySQL Data Transfer

Source Server         : localhost_3306
Source Server Version : 50628
Source Host           : localhost:3306
Source Database       : player_loss_intervene

Target Server Type    : MYSQL
Target Server Version : 50628
File Encoding         : 65001

Date: 2021-09-16 17:31:43
*/

SET FOREIGN_KEY_CHECKS=0;

-- ----------------------------
-- Table structure for recommend_gift
-- ----------------------------
DROP TABLE IF EXISTS `recommend_gift`;
CREATE TABLE `recommend_gift` (
  `id` bigint(20) NOT NULL AUTO_INCREMENT,
  `role_id` int(11) NOT NULL,
  `action` int(11) NOT NULL,
  `giftid` int(11) NOT NULL,
  `ds` date NOT NULL DEFAULT '2021-08-25',
  `timestemp` timestamp NOT NULL DEFAULT '2021-08-25 10:00:00' ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `role_id` (`role_id`) USING BTREE,
  KEY `action` (`action`) USING BTREE,
  KEY `giftid` (`giftid`) USING BTREE
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
