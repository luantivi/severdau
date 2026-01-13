ALTER TABLE `recharge_gift`
ADD COLUMN `rewardRatio`  varchar(400)  NOT NULL DEFAULT '' AFTER `discount`;

INSERT INTO `db_update` (`descript`) VALUES ('20220506recharge_gift表增加奖励倍率字段');
