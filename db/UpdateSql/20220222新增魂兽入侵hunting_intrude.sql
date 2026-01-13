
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
