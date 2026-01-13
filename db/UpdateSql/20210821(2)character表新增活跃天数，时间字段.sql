ALTER TABLE `character`
ADD COLUMN `cumulateDays`  int(11) NOT NULL DEFAULT 0 AFTER `godType`,
ADD COLUMN `cumulateOnlineTime`  int(11) NOT NULL DEFAULT 0 AFTER `cumulateDays`;