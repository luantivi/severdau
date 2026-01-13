ALTER TABLE `recharge`
MODIFY COLUMN `accumulate_price`  float(11,0) NULL DEFAULT 0 AFTER `accumulate_daily`;

