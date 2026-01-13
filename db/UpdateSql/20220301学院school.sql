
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

INSERT INTO `db_update` (`descript`) VALUES ('20211113(1)新增学院表school');


DROP TABLE IF EXISTS `school_task`;
CREATE TABLE `school_task` (
  `uid` int(11) unsigned NOT NULL,
  `taskId` int(11) NOT NULL DEFAULT '0',
  `taskType` smallint(6) NOT NULL DEFAULT '0',
  `curNum` int(11) NOT NULL DEFAULT '0',
  `rewarded` int(4) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`,`taskId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

INSERT INTO `db_update` (`descript`) VALUES ('20211113(2)新增学院任务表school_task');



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

INSERT INTO `db_update` (`descript`) VALUES ('20211113新增答题表(3)answer_question');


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

INSERT INTO `db_update` (`descript`) VALUES ('20211109新增学院任务完成表school_task_finish');


ALTER TABLE `character_resource`
ADD COLUMN `schoolCoin`  int(11) NOT NULL DEFAULT 0 AFTER `crossChallengeCoin`;

INSERT INTO `db_update` (`descript`) VALUES ( '20211113新增学院货币');