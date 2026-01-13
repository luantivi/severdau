-- ----------------------------
-- Table structure for cross_battle
-- ----------------------------
DROP TABLE IF EXISTS `cross_challenge`;
CREATE TABLE `cross_challenge` (
  `uid` int(11) unsigned NOT NULL,
  `rank` int(11) DEFAULT '0',
  `historyMaxRank` smallint(5) DEFAULT '0',
  `level` smallint(5) DEFAULT '1',
  `star` smallint(5) DEFAULT '0',
  `timeKey` smallint(5) DEFAULT '0',
  `historyMaxStar` smallint(5) DEFAULT '0',
  `fightTotal` int(11) DEFAULT '0',
  `winTotal` int(11) DEFAULT '0',
  `activeReward` smallint(2) DEFAULT '0',
  `preliminaryReward` smallint(2) DEFAULT '0',
  `serverReward` smallint(2) DEFAULT '1',
  `dailyFight` int(11) DEFAULT '0',
  `seasonFight` int(11) DEFAULT '0',
  `battleTeam` smallint(2) DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

insert into `cross_challenge` (uid) select uid from `character`;


ALTER TABLE `game_counter`
ADD COLUMN `CrossChallengeCount`  smallint(5) NOT NULL DEFAULT 5,
ADD COLUMN `CrossChallengeBuyCount`  smallint(5) NOT NULL DEFAULT 0;

ALTER TABLE `hero`
ADD COLUMN  `cross_challenge_queue_num` smallint(6) NOT NULL DEFAULT '0',
ADD COLUMN  `cross_challenge_position_num` smallint(6) NOT NULL DEFAULT '0';

ALTER TABLE `character_resource` 
ADD COLUMN  `crossChallengeCoin` int(11) NOT NULL DEFAULT '0';


CREATE TABLE `warehouse_resource` (
  `uid` int(11) unsigned NOT NULL,
  `gold` bigint(20) unsigned NOT NULL DEFAULT '0',
  `soulPower` bigint(20) unsigned NOT NULL DEFAULT '0',
  `soulDust` bigint(20) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

INSERT INTO `warehouse_resource` (uid) SELECT uid FROM `character`;


CREATE TABLE `warehouse_soulring` (
  `uid` bigint(20) unsigned NOT NULL,
  `ownerUid` int(11) unsigned NOT NULL,
  `getTime` int(11) NOT NULL DEFAULT '0',
  `rewards` varchar(100) NOT NULL DEFAULT '',
  `param` varchar(100) NOT NULL DEFAULT '',
  `getState` int(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`),
  KEY `order` (`ownerUid`,`getState`,`getTime`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;


ALTER TABLE `warehouse_soulring`
DROP INDEX `order` ,
ADD INDEX `idx_owner_state_time` (`ownerUid`, `getState`, `getTime`) USING BTREE ;

INSERT INTO `db_update` (`descript`) VALUES ('20220113update'); 