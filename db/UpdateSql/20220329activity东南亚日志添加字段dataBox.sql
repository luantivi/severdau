ALTER TABLE `activity`
add COLUMN `dataBox` varchar(200) NOT NULL DEFAULT '';

INSERT INTO `db_update` (`descript`) VALUES ('20220322activity东南亚日志添加字段dataBox');
