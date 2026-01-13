/*
Navicat MySQL Data Transfer

Source Server         : localhost_3306
Source Server Version : 50628
Source Host           : localhost:3306
Source Database       : player_loss_intervene

Target Server Type    : MYSQL
Target Server Version : 50628
File Encoding         : 65001

Date: 2021-09-14 18:23:52
*/

SET FOREIGN_KEY_CHECKS=0;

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

-- ----------------------------
-- Records of user_growth_churn_pred_user
-- ----------------------------
