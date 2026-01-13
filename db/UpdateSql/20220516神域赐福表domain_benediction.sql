drop table if exists domain_benediction;
create table domain_benediction
(
    uid             int(32)     default 0 not null,
    currSuccNum     int(10)     default 0 not null,
    currFreeNum     int(10)     default 0 not null,
    currHalfNum     int(0)      default 0 not null,
    currIntegralNum int(64)     default 0 not null,
    getAwardId      varchar(64) default '' not null,
    strBaseAward    varchar(64) default '' not null
)
    comment '神域赐福';

INSERT INTO `domain_benediction` (uid) SELECT uid FROM `character`;

INSERT INTO `db_update` (`descript`) VALUES ('20220413神域赐福表domain_benediction');



ALTER TABLE `domain_benediction`
ADD COLUMN `curDrawType`  smallint(5) NOT NULL DEFAULT 0 AFTER `strBaseAward`;

INSERT INTO `db_update` (`descript`) VALUES ('20220415神域赐福表domain_benediction增加当前抽卡类型记录');




alter table domain_benediction
    modify getAwardId varchar(256) default '' not null;

INSERT INTO `db_update` (`descript`) VALUES ('20220421神域赐福领取奖励字段增加domain_benediction');



ALTER TABLE character_resource 
ADD COLUMN spaceTimeCoin int(11) NOT NULL DEFAULT 0 AFTER schoolCoin,
ADD COLUMN prayCoin int(11) NOT NULL DEFAULT 0 AFTER spaceTimeCoin;

INSERT INTO db_update (`descript`) VALUES ('20220411character_resource表增加时空币，祈愿币');