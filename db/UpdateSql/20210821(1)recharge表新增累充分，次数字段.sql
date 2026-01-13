ALTER TABLE `recharge`
ADD COLUMN `accumulate_money`  float(11,0) NULL DEFAULT 0 AFTER `accumulate_price`,
ADD COLUMN `payCount`  smallint(6) NOT NULL DEFAULT 0 AFTER `accumulateRechargeRewards`;