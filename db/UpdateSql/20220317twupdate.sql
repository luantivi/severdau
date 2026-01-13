
-- ----------------------------
-- Table structure for hunting_intrude
-- ----------------------------
DROP TABLE IF EXISTS `hunting_intrude`;
CREATE TABLE `hunting_intrude` (
  `id` bigint(20) unsigned NOT NULL,
  `uid` int(11) NOT NULL,
  `intrudeId` int(11) NOT NULL DEFAULT '0',
  `limitJob` tinyint(2) NOT NULL DEFAULT '0',
  `endTime` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  `buffSuitId` int(11) NOT NULL,
  PRIMARY KEY (`id`),
  KEY `index_uid` (`uid`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

alter table hunting add COLUMN `intrudeHeroPos` varchar(200) NOT NULL DEFAULT '';

CREATE TABLE `pet_egg` (
  `uid` bigint(20) unsigned NOT NULL,
  `ownerUid` int(11) unsigned NOT NULL,
  `id` int(11) NOT NULL DEFAULT '0',
  `hatchStartTime` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`),
  KEY `idx_ownerUid` (`ownerUid`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;


DROP TABLE IF EXISTS `pet`;
CREATE TABLE `pet` (
  `petUid` bigint(20) unsigned NOT NULL,
  `ownerUid` int(11) unsigned NOT NULL,
  `petId` int(11) NOT NULL DEFAULT '0',
  `aptitude` int(11) NOT NULL DEFAULT '0',
  `level` int(11) NOT NULL DEFAULT '0',
  `breakLevel` int(11) NOT NULL DEFAULT '0',
  `summonState` smallint(6) NOT NULL DEFAULT '0' COMMENT '1为召唤状态，0为未召唤',
  `inbornSkillsLevel` varchar(100) NOT NULL DEFAULT '',
  `passiveSkills` varchar(255) NOT NULL DEFAULT '',
  `shape` float(11,2) NOT NULL DEFAULT '0.00',
  `satiety` smallint(5) NOT NULL DEFAULT '0',
  `lastFeedTime` int(11) NOT NULL DEFAULT '0',
  `satietyUpdateTime` int(11) NOT NULL DEFAULT '0',
  `satietyProtectFlag` smallint(5) NOT NULL DEFAULT '0',
  PRIMARY KEY (`petUid`),
  KEY `idx_ownerUid` (`ownerUid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;



ALTER TABLE `main_battle_queue`
ADD COLUMN `petUid`  bigint(20) UNSIGNED NOT NULL DEFAULT 0 AFTER `heroPos`;


CREATE TABLE `pet_dungeon_queue` (
  `uid` int(11) unsigned NOT NULL,
  `queueType` smallint(5) NOT NULL DEFAULT '0',
  `queue1Pet` bigint(20) unsigned NOT NULL DEFAULT '0',
  `queue2Pet` bigint(20) unsigned NOT NULL DEFAULT '0',
  `queue3Pet` bigint(20) unsigned NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`,`queueType`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;



-- ----------------------------
-- Table structure for school
-- ----------------------------
DROP TABLE IF EXISTS `school`;
CREATE TABLE `school` (
  `uid` int(11) NOT NULL,
  `schoolId` smallint(4) NOT NULL DEFAULT '0',
  `poolLevel` int(11) NOT NULL DEFAULT '1',
  `poolItemId` int(11) NOT NULL DEFAULT '0',
  `buffStartTime` datetime NOT NULL DEFAULT '2021-01-01 00:00:01',
  `randomSchoolReward` int(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO school (uid) SELECT uid FROM chapter;


DROP TABLE IF EXISTS `school_task`;
CREATE TABLE `school_task` (
  `uid` int(11) unsigned NOT NULL,
  `taskId` int(11) NOT NULL DEFAULT '0',
  `taskType` smallint(6) NOT NULL DEFAULT '0',
  `curNum` int(11) NOT NULL DEFAULT '0',
  `rewarded` int(4) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`,`taskId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;


DROP TABLE IF EXISTS `answer_question`;
CREATE TABLE `answer_question` (
  `uid` int(11) unsigned NOT NULL,
  `type` smallint(6) NOT NULL DEFAULT '1',
  `questions` varchar(100) NOT NULL DEFAULT '',
  `accumulateRewards` varchar(255) NOT NULL DEFAULT '',
  `startTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  `rewarded` int(4) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`,`type`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

INSERT INTO `answer_question` (uid) SELECT uid FROM `character`;


CREATE TABLE `school_task_finish` (
  `uid` int(11) unsigned NOT NULL,
  `period` int(11) NOT NULL DEFAULT '0',
  `dailyFinishNum` int(11) NOT NULL DEFAULT '0',
  `dailyReward` varchar(50) NOT NULL DEFAULT '',
  `weeklyFinishNum` int(11) NOT NULL DEFAULT '0',
  `weeklyReward` varchar(50) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

INSERT INTO `school_task_finish` (uid) SELECT uid FROM `character`;



ALTER TABLE `character_resource`
ADD COLUMN `schoolCoin`  int(11) NOT NULL DEFAULT 0 AFTER `crossChallengeCoin`;

INSERT INTO `db_update` (`descript`) VALUES ( '20220314update');