ALTER TABLE `island_challenge`
MODIFY COLUMN `winInfo`  varchar(100) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' AFTER `soulBoneList`;

