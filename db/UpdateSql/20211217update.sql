CREATE TABLE `diamond_rebate` (
  `uid` int(11) unsigned NOT NULL,
  `consumeDiamond` int(11) NOT NULL DEFAULT '0',
  `getList` varchar(100) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

INSERT INTO `diamond_rebate` (uid) SELECT uid FROM `character`;

ALTER TABLE `webpay_recharge_rebate`
ADD COLUMN `payMode`  smallint(5) NOT NULL DEFAULT 0 AFTER `conditionCurNum`,
ADD COLUMN `loginMark`  smallint(5) NOT NULL DEFAULT 0 AFTER `money`;

INSERT INTO `db_update` (`descript`) VALUES ('20211206update_diamond_rebate');


