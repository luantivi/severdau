DROP TABLE IF EXISTS `space_time_tower`;
CREATE TABLE `space_time_tower` (
  `uid` int(11) unsigned NOT NULL,
  `towerLevel` smallint(5) NOT NULL DEFAULT '1',
  `passedTopLevel` smallint(5) NOT NULL DEFAULT '0',
  `heroPool` varchar(100) NOT NULL DEFAULT '',
  `cardPoolRefreshNum` smallint(5) NOT NULL DEFAULT '0' COMMENT '卡池刷新次数',
  `eventType` smallint(5) NOT NULL DEFAULT '0',
  `param` varchar(50) NOT NULL DEFAULT '',
  `startTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  `getAwardId` varchar(255) DEFAULT '',
  `failCount` smallint(5) NOT NULL DEFAULT '0',
  `consumeCoins` int(11) NOT NULL DEFAULT '0',
  `shopProductId` varchar(32) NOT NULL DEFAULT '',
  `currProductBuyNum` varchar(32) NOT NULL DEFAULT '',
  `guideSoulRestCounts` varchar(500) NOT NULL DEFAULT '',
  `optionalGuideSoulItems` varchar(50) NOT NULL DEFAULT '',
  `started` smallint(5) NOT NULL DEFAULT '0',
  `period` int(11) NOT NULL DEFAULT '1',
  `passed` smallint(5) NOT NULL DEFAULT '0',
  `periodPassedBefore` int(11) NOT NULL DEFAULT '0',
  `stageRewardPeriod` int(11) NOT NULL DEFAULT '1',
  `pastRewardsState` smallint(5) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

INSERT INTO `space_time_tower` (uid) SELECT uid FROM `character`;

INSERT INTO `db_update` (`descript`) VALUES ('20220627新增时空塔表space_time_tower');

DROP TABLE IF EXISTS `space_time_hero`;
CREATE TABLE `space_time_hero` (
  `uid` int(11) unsigned NOT NULL,
  `heroId` smallint(6) NOT NULL DEFAULT '0',
  `stepLevel` smallint(5) NOT NULL DEFAULT '0',
  `godType` smallint(5) NOT NULL DEFAULT '0',
  `positionNum` smallint(5) NOT NULL DEFAULT '-1',
  PRIMARY KEY (`uid`,`heroId`),
  KEY `idx_uid` (`uid`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

INSERT INTO `db_update` (`descript`) VALUES ('20220627新增时空英雄表space_time_hero');

DROP TABLE IF EXISTS `space_time_monster`;
CREATE TABLE `space_time_monster` (
  `id` smallint(5) unsigned NOT NULL,
  `period` int(11) NOT NULL DEFAULT '1' COMMENT '期数',
  `passed` smallint(5) NOT NULL DEFAULT '0',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

INSERT INTO `space_time_monster` (`id`) VALUES (1);

INSERT INTO `db_update` (`descript`) VALUES ('20220627新增space_time_monster表');


ALTER TABLE `game_counter`
ADD COLUMN `SpaceTimeTowerCount` smallint(5) NOT NULL DEFAULT 0 AFTER `CrossChallengeBuyCount`,
ADD COLUMN `SpaceTimeTowerBuyCount`  smallint(5) NOT NULL DEFAULT 0 AFTER `SpaceTimeTowerCount`;

INSERT INTO `db_update` (`descript`) VALUES ('20220627game_counter表时空塔次数');