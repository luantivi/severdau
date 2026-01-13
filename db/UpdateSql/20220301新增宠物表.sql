CREATE TABLE `pet_egg` (
  `uid` bigint(20) unsigned NOT NULL,
  `ownerUid` int(11) unsigned NOT NULL,
  `id` int(11) NOT NULL DEFAULT '0',
  `hatchStartTime` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`),
  KEY `idx_ownerUid` (`ownerUid`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

INSERT INTO `db_update` (`descript`) VALUES ('20220111新增宠物蛋表pet_egg');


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

INSERT INTO `db_update` (`descript`) VALUES ('20220111重建宠物表pet');


ALTER TABLE `main_battle_queue`
ADD COLUMN `petUid`  bigint(20) UNSIGNED NOT NULL DEFAULT 0 AFTER `heroPos`;

INSERT INTO `db_update` (`descript`) VALUES ('20220111main_battle_queue表增加字段petUid');


CREATE TABLE `pet_dungeon_queue` (
  `uid` int(11) unsigned NOT NULL,
  `queueType` smallint(5) NOT NULL DEFAULT '0',
  `queue1Pet` bigint(20) unsigned NOT NULL DEFAULT '0',
  `queue2Pet` bigint(20) unsigned NOT NULL DEFAULT '0',
  `queue3Pet` bigint(20) unsigned NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`,`queueType`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

INSERT INTO `db_update` (`descript`) VALUES ('20220117新增宠物副本表pet_dungeon_queue');