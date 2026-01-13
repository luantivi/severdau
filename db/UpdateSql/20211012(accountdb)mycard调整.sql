ALTER TABLE `mycard_activity`
ADD COLUMN `time`  int NULL DEFAULT 0 AFTER `id`;

ALTER TABLE `mycard_activity`
ADD INDEX `u_i_t` (`used`, `id`, `time`) ,
ADD INDEX `u` (`used`) ;

