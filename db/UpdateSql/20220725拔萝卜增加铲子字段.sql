ALTER TABLE `trident`
ADD COLUMN `shovelNum`  int(11) NOT NULL DEFAULT 0 AFTER `totalGotReward`;

INSERT INTO `db_update` (`descript`) VALUES ('20220330trident表增加铲子数量字段');
