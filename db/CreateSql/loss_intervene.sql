/*
Navicat MySQL Data Transfer

Source Server         : localhost
Source Server Version : 50628
Source Host           : localhost:3306
Source Database       : aaaaaaaaaa

Target Server Type    : MYSQL
Target Server Version : 50628
File Encoding         : 65001

Date: 2021-09-24 18:44:46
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

-- ----------------------------
-- Table structure for user_growth_churn_pred_user
-- ----------------------------
DROP TABLE IF EXISTS `user_growth_churn_pred_user`;
CREATE TABLE `user_growth_churn_pred_user` (
  `id` bigint(20) unsigned NOT NULL AUTO_INCREMENT COMMENT '自增主键ID',
  `uid` varchar(25) NOT NULL DEFAULT '' COMMENT '用户id--role_id',
  `ds` date NOT NULL DEFAULT '2000-01-01' COMMENT '记录时间标识',
  `type` int(11) NOT NULL DEFAULT '0',
  `op` int(11) NOT NULL DEFAULT '0' COMMENT '操作类型，1:干预，0:不干预',
  `ctime` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '创建时间',
  `mtime` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '修改时间',
  PRIMARY KEY (`id`),
  UNIQUE KEY `ds_uid_idx` (`uid`,`ds`),
  KEY `idx_uid` (`uid`) USING BTREE,
  KEY `idx_ds_op` (`ds`,`op`) USING BTREE,
  KEY `idx_ds` (`ds`) USING BTREE,
  KEY `ix_ctime` (`ctime`) USING BTREE,
  KEY `ix_mtime` (`mtime`) USING BTREE
) ENGINE=InnoDB AUTO_INCREMENT=5250 DEFAULT CHARSET=utf8 COMMENT='用户增长_流失预测用户人群包';
