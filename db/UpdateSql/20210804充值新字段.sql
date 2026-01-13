ALTER TABLE `vmail_recharge_order`
ADD COLUMN `payCurrency`  varchar(255) NULL DEFAULT '' AFTER `makeTime`;

ALTER TABLE `recharge_history`
ADD COLUMN `payCurrency`  varchar(255) NULL DEFAULT '' AFTER `getTime`;

