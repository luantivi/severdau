
SET FOREIGN_KEY_CHECKS=0;

-- ----------------------------
-- Table structure for days_recharge
-- ----------------------------
DROP TABLE IF EXISTS `days_recharge`;
CREATE TABLE `days_recharge` (
  `uid` int(11) NOT NULL,
  `rechargeId` varchar(500) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO `days_recharge` (uid) SELECT uid FROM `character`;

INSERT INTO `db_update` (`descript`) VALUES ('20220218新增n日连续充值表days_recharge');

