ALTER TABLE `limit_time_gift` 
ADD COLUMN `isSdkGift` SMALLINT (5) NOT NULL DEFAULT 0;

INSERT INTO `db_update` (`descript`) VALUES ('20210916limit_time_gift新增字段isSdkGift');