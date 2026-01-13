CREATE TABLE `main_battle_queue` (
  `uid` int(11) unsigned NOT NULL,
  `queueNum` smallint(5) NOT NULL DEFAULT '0',
  `queueName` varchar(64) NOT NULL DEFAULT '',
  `battleState` smallint(5) NOT NULL DEFAULT '0',
  `heroPos` varchar(100) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`,`queueNum`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

INSERT INTO `db_update` (`descript`) VALUES ('20210812新增主站阵容表main_battle_queue');