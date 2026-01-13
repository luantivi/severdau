ALTER TABLE `activity`
add COLUMN `dataBox` varchar(200) NOT NULL DEFAULT '';

CREATE TABLE `shrekland` (
  `uid` int(11) unsigned NOT NULL,
  `rewardLevel` smallint(5) NOT NULL DEFAULT '1',
  `stepIndex` smallint(5) NOT NULL DEFAULT '0',
  `score` int(11) NOT NULL DEFAULT '0',
  `gridRewards` varchar(255) NOT NULL DEFAULT '',
  `scoreRewards` varchar(100) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

INSERT INTO `shrekland` (uid) SELECT uid FROM `character`;

INSERT INTO `db_update` (`descript`) VALUES ('20220331shrekland');
