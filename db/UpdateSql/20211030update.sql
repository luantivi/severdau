ALTER TABLE `mid_autumn`
ADD COLUMN `curSpecialDiscountRatio`  smallint(6) NOT NULL DEFAULT 0 AFTER `freeUsed`;

INSERT INTO `db_update` (`descript`) VALUES ('20211018mid_autumn');


ALTER TABLE `shop_item`
ADD COLUMN `activityRefreshed`  tinyint(1) NOT NULL DEFAULT 0 AFTER `refreshCount`;

INSERT INTO `db_update` (`descript`) VALUES ('20210923shop_item_addColumn');



DROP TABLE IF EXISTS `theme_firework`;
CREATE TABLE `theme_firework` (
  `uid` int(11) unsigned NOT NULL,
  `score` int(11) NOT NULL DEFAULT '0',
  `highestUseCount` smallint(6) NOT NULL DEFAULT '0',
  `scoreRewards` varchar(100) NOT NULL DEFAULT '',
  `highestUseCountRewards` varchar(100) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

INSERT INTO `theme_firework` (uid) SELECT uid FROM `character`;

INSERT INTO `db_update` (`descript`) VALUES ('20210917theme_firework');