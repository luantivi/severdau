
-- ----------------------------
-- Table structure for activity_special_current
-- ----------------------------
DROP TABLE IF EXISTS `activity_special_current`;
CREATE TABLE `activity_special_current` (
  `pc_uid` int(11) unsigned NOT NULL,
  `activity_id` int(11) NOT NULL,
  `cur_num` float(11,2) NOT NULL DEFAULT '0.00',
  `state` tinyint(2) NOT NULL DEFAULT '0',
  PRIMARY KEY (`pc_uid`,`activity_id`),
  KEY `uid` (`pc_uid`,`activity_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;


ALTER TABLE `recharge`
MODIFY COLUMN `accumulate_price`  float(11,2) NULL DEFAULT 0 AFTER `accumulate_daily`,
MODIFY COLUMN `accumulate_money`  float(11,2) NULL DEFAULT 0 AFTER `accumulate_price`,
MODIFY COLUMN `lastCommonRechargeTime`  float(11,2) NOT NULL DEFAULT 0 AFTER `accumulateOnceMaxMoney`;

