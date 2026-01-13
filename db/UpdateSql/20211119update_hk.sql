CREATE TABLE `nine_test` (
  `uid` int(11) unsigned NOT NULL,
  `score` int(11) NOT NULL DEFAULT '0',
  `curRewards` varchar(100) NOT NULL DEFAULT '',
  `indexRewards` varchar(100) NOT NULL DEFAULT '',
  `scoreRewards` varchar(100) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

INSERT INTO `nine_test` (uid) SELECT uid FROM `character`;

CREATE TABLE `webpay_recharge_rebate` (
  `uid` int(11) unsigned NOT NULL,
  `id` int(11) NOT NULL DEFAULT '1',
  `isGet` smallint(5) NOT NULL DEFAULT '0',
  `conditionCurNum` varchar(100) NOT NULL DEFAULT '',
  `money` float(11,2) NOT NULL DEFAULT '0.00',
  PRIMARY KEY (`uid`,`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

INSERT INTO `webpay_recharge_rebate` (uid) SELECT uid FROM `character`;


INSERT INTO `db_update` (`descript`) VALUES ('20211119nine_testandwebpay_recharge_rebate');