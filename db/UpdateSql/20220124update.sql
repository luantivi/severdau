-- ----------------------------
-- Table structure for xuan_box
-- ----------------------------
DROP TABLE IF EXISTS `xuan_box`;
CREATE TABLE `xuan_box` (
  `uid` int(11) NOT NULL,
  `lucky` int(11) NOT NULL DEFAULT '0',
  `luckySum` int(11) NOT NULL DEFAULT '0',
  `rewardList` varchar(100) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;


INSERT INTO `xuan_box` (uid) SELECT uid from `character`;

-- ----------------------------
-- Table structure for wish_lantern
-- ----------------------------
DROP TABLE IF EXISTS `wish_lantern`;
CREATE TABLE `wish_lantern` (
  `uid` int(11) NOT NULL,
  `boxIndex` smallint(4) NOT NULL DEFAULT '0',
  `resetCount` int(11) NOT NULL DEFAULT '0',
  `lanternIndex` varchar(100) NOT NULL DEFAULT '',
  `rewardBoxIndex` varchar(100) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

insert into `wish_lantern` (uid) select uid from `character`;


ALTER TABLE `recharge`
ADD COLUMN `newGiftScore`  int(11) NOT NULL DEFAULT 0 AFTER `accumulateRechargeRewards`,
ADD COLUMN `newGiftRewards`  varchar(255) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' AFTER `newGiftScore`;

ALTER TABLE `limit_time_gift`
add COLUMN `dataBox` varchar(20) NOT NULL DEFAULT '';

INSERT INTO `db_update` (`descript`) VALUES ('20220127update');