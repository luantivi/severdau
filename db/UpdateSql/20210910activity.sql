
-- ----------------------------
-- Table structure for activity
-- ----------------------------
DROP TABLE IF EXISTS `activity`;
CREATE TABLE `activity` (
  `uid` int(11) unsigned NOT NULL,
  `runaway` int(11) NOT NULL,
  `runawayTime` int(11) NOT NULL,
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;


-- ----------------------------
-- Table structure for activity_runaway_current
-- ----------------------------
DROP TABLE IF EXISTS `activity_runaway_current`;
CREATE TABLE `activity_runaway_current` (
  `pc_uid` int(11) unsigned NOT NULL,
  `activity_id` int(11) NOT NULL,
  `cur_num` int(11) NOT NULL DEFAULT '0',
  `state` tinyint(2) NOT NULL DEFAULT '0',
  PRIMARY KEY (`pc_uid`,`activity_id`),
  KEY `uid` (`pc_uid`,`activity_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

ALTER TABLE `activity`
MODIFY COLUMN `runaway`  int(11) NOT NULL DEFAULT 0 AFTER `uid`,
MODIFY COLUMN `runawayTime`  int(11) NOT NULL DEFAULT 0 AFTER `runaway`;


INSERT INTO `activity` (uid) SELECT uid FROM `character`;