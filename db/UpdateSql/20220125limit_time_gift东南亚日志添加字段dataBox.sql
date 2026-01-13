ALTER TABLE `limit_time_gift`
add COLUMN `dataBox` varchar(20) NOT NULL DEFAULT '';

INSERT INTO `db_update` (`descript`) VALUES ('20220125limit_time_gift东南亚日志添加字段dataBox');