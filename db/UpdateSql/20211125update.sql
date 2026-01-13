ALTER TABLE `recharge_history`
ADD COLUMN `payMode`  varchar(20) NULL DEFAULT '' AFTER `payCurrency`;


INSERT INTO `db_update` (`descript`) VALUES ('20211125离线充值问题');