CREATE TABLE `drift_explore_task` (
  `uid` int(11) unsigned NOT NULL,
  `taskId` int(11) NOT NULL DEFAULT '0',
  `taskType` smallint(6) NOT NULL DEFAULT '0',
  `curNum` int(11) NOT NULL DEFAULT '0',
  `rewarded` int(4) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`,`taskId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE `drift_explore` (
  `uid` int(11) unsigned NOT NULL,
  `curNum` int(11) NOT NULL DEFAULT '0',
  `rewarded` int(4) NOT NULL DEFAULT '0',
  `refreshTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  `period`  int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

INSERT INTO `drift_explore` (uid) SELECT uid FROM `character`;

INSERT INTO `db_update` (`descript`) VALUES ('20220701新增drift_explore表漂流探宝');
INSERT INTO `db_update` (`descript`) VALUES ('20220701新增drift_explore_task表漂流探宝');

ALTER TABLE `character_resource`
ADD COLUMN `driftExploreCoin`  int(11) NOT NULL DEFAULT 0 AFTER `prayCoin`;

INSERT INTO `db_update` (`descript`) VALUES ('20220701character_resource表增加漂流币字段');
