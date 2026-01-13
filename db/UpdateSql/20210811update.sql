-- ----------------------------
-- Table structure for roulette
-- ----------------------------
DROP TABLE IF EXISTS `roulette`;
CREATE TABLE `roulette` (
  `uid` int(11) NOT NULL,
  `score` int(11) NOT NULL DEFAULT '0',
  `idList` varchar(100) NOT NULL DEFAULT '',
  `rewardList` varchar(50) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
INSERT INTO `roulette` (uid) SELECT uid FROM `character`;

ALTER TABLE `game_counter`
ADD COLUMN `RouletteBuyCount`  smallint(5) NOT NULL DEFAULT 0 AFTER `CampBoxCount`;


CREATE TABLE `canoe` (
  `uid` int(11) unsigned NOT NULL,
  `curDistance` int(11) NOT NULL DEFAULT '0',
  `score` int(11) NOT NULL DEFAULT '0',
  `matchRewards` varchar(100) NOT NULL DEFAULT '',
  `trainCount` smallint(6) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

INSERT INTO `canoe` (uid) SELECT uid FROM `character`;


ALTER TABLE `island_high_gift`
ADD COLUMN `subType`  smallint(5) NOT NULL DEFAULT 1 AFTER `uid`,
DROP PRIMARY KEY,
ADD PRIMARY KEY (`uid`, `subType`);

INSERT INTO `db_update` (`descript`) VALUES ('20210811');