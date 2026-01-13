ALTER TABLE drift_explore_task MODIFY `curNum` float(11,2) NOT NULL DEFAULT '0';

INSERT INTO `db_update` (`descript`) VALUES ('20220803drift_explore表修改curNum字段类型为float');