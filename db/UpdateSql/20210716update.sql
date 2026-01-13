-- ----------------------------
-- Table structure for hidden_weapon
-- ----------------------------
DROP TABLE IF EXISTS `hidden_weapon`;
CREATE TABLE `hidden_weapon` (
  `uid` bigint(20) unsigned NOT NULL,
  `ownerUid` int(11) NOT NULL DEFAULT '0',
  `typeId` int(11) NOT NULL DEFAULT '0',
  `star` smallint(3) NOT NULL DEFAULT '0',
  `level` smallint(5) NOT NULL DEFAULT '0',
  `needStar` tinyint(1) NOT NULL DEFAULT '0',
  `wash` varchar(50) NOT NULL DEFAULT '',
  `equipHeroId` smallint(5) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`),
  KEY `uid` (`uid`),
  KEY `uid_ownerUid` (`uid`,`ownerUid`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;



DROP TABLE IF EXISTS `shrek_invitation`;
CREATE TABLE `shrek_invitation` (
  `uid` int(11) unsigned NOT NULL,
  `id` smallint(5) NOT NULL DEFAULT '0',
  `getState` smallint(5) NOT NULL DEFAULT '0',
  `getTime` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`,`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;



INSERT INTO `db_update` (`descript`) VALUES ('20210716');
