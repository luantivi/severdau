ALTER TABLE `email_items`
MODIFY COLUMN `body`  varchar(2550) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL AFTER `from_name`;

