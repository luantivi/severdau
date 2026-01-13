ALTER TABLE `activity_current`
MODIFY COLUMN `state`  int(2) NOT NULL DEFAULT 0 AFTER `cur_num`;

ALTER TABLE `character`
MODIFY COLUMN `job`  int(3) NOT NULL DEFAULT 1 AFTER `level`,
MODIFY COLUMN `sex`  int(3) NOT NULL DEFAULT 1 AFTER `job`,
MODIFY COLUMN `camp`  int(3) NOT NULL DEFAULT 0 AFTER `hero`;

ALTER TABLE `god_path`
MODIFY COLUMN `assignFight`  int(1) NOT NULL DEFAULT 0 AFTER `secretAreaTier`,
MODIFY COLUMN `trainBodyBuy`  int(1) NOT NULL DEFAULT 0 AFTER `sevenFightHP`,
MODIFY COLUMN `heightBought`  int(1) NOT NULL DEFAULT 0 AFTER `heightAction`;

ALTER TABLE `hero_travel`
MODIFY COLUMN `slot`  int(2) NULL DEFAULT 0 AFTER `heroId`;

ALTER TABLE `mid_autumn`
MODIFY COLUMN `freeUsed`  int(1) NOT NULL DEFAULT 0 AFTER `curDiscount`;

ALTER TABLE `recharge`
MODIFY COLUMN `growthFund`  int(4) NOT NULL DEFAULT 0 AFTER `weekCardEnd`;

ALTER TABLE `recharge_history`
MODIFY COLUMN `way`  int(2) NULL DEFAULT 0 AFTER `money`,
MODIFY COLUMN `isDelete`  int(2) NULL DEFAULT 0 AFTER `way`,
MODIFY COLUMN `createState`  int(2) NULL DEFAULT 0 AFTER `isDelete`,
MODIFY COLUMN `makeState`  int(2) NULL DEFAULT 0 AFTER `createState`,
MODIFY COLUMN `getState`  int(2) NULL DEFAULT 0 AFTER `makeState`;

ALTER TABLE `shop_item`
MODIFY COLUMN `shopType`  int(3) NOT NULL DEFAULT 0 AFTER `uid`,
MODIFY COLUMN `activityRefreshed`  int(1) NOT NULL DEFAULT 0 AFTER `refreshCount`;

ALTER TABLE `task_current`
MODIFY COLUMN `param_type`  int(11) NOT NULL DEFAULT 0 AFTER `task_id`;

ALTER TABLE `task_passcard`
MODIFY COLUMN `rewarded`  int(4) NOT NULL DEFAULT 0 AFTER `time`;

ALTER TABLE `vmail_recharge_order`
MODIFY COLUMN `way`  int(2) NULL DEFAULT 0 AFTER `money`;

ALTER TABLE `welfare_trigger`
MODIFY COLUMN `state`  int(2) NOT NULL DEFAULT 0 AFTER `id`;

ALTER TABLE `activity_runaway_current`
MODIFY COLUMN `state`  int(2) NOT NULL DEFAULT 0 AFTER `cur_num`;

ALTER TABLE `activity_special_current`
MODIFY COLUMN `state`  int(2) NOT NULL DEFAULT 0 AFTER `cur_num`;

INSERT INTO `db_update` (`descript`) VALUES ('20211228tinyinttoint');