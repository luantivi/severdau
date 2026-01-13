ALTER TABLE `recharge_gift`
MODIFY COLUMN `giftItemId`  varchar(2000) NOT NULL DEFAULT '' AFTER `giftType`,
MODIFY COLUMN `buyCount`  varchar(1000) NOT NULL DEFAULT '' AFTER `giftItemId`;
