/*
Navicat MySQL Data Transfer

Source Server         : gamedb1-tw_10001-10050
Source Server Version : 50718
Source Host           : 10.212.11.37:3306
Source Database       : gamedb_dldl_tw_10001

Target Server Type    : MYSQL
Target Server Version : 50718
File Encoding         : 65001

Date: 2022-02-23 09:16:53
*/

SET FOREIGN_KEY_CHECKS=0;

-- ----------------------------
-- Table structure for action
-- ----------------------------
DROP TABLE IF EXISTS `action`;
CREATE TABLE `action` (
  `uid` int(11) NOT NULL,
  `id` int(11) NOT NULL,
  `curNum` int(11) NOT NULL,
  `state` int(11) NOT NULL,
  `time` int(11) NOT NULL,
  `Infos` varchar(500) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`,`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for activity
-- ----------------------------
DROP TABLE IF EXISTS `activity`;
CREATE TABLE `activity` (
  `uid` int(11) unsigned NOT NULL,
  `runaway` int(11) NOT NULL DEFAULT '0',
  `runawayTime` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for activity_current
-- ----------------------------
DROP TABLE IF EXISTS `activity_current`;
CREATE TABLE `activity_current` (
  `pc_uid` int(11) unsigned NOT NULL,
  `activity_id` int(11) NOT NULL,
  `cur_num` int(11) NOT NULL DEFAULT '0',
  `state` int(2) NOT NULL DEFAULT '0',
  `param` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`pc_uid`,`activity_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for activity_runaway_current
-- ----------------------------
DROP TABLE IF EXISTS `activity_runaway_current`;
CREATE TABLE `activity_runaway_current` (
  `pc_uid` int(11) unsigned NOT NULL,
  `activity_id` int(11) NOT NULL,
  `cur_num` int(11) NOT NULL DEFAULT '0',
  `state` int(2) NOT NULL DEFAULT '0',
  PRIMARY KEY (`pc_uid`,`activity_id`),
  KEY `uid` (`pc_uid`,`activity_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for activity_special_current
-- ----------------------------
DROP TABLE IF EXISTS `activity_special_current`;
CREATE TABLE `activity_special_current` (
  `pc_uid` int(11) unsigned NOT NULL,
  `activity_id` int(11) NOT NULL,
  `cur_num` float(11,2) NOT NULL DEFAULT '0.00',
  `state` int(2) NOT NULL DEFAULT '0',
  PRIMARY KEY (`pc_uid`,`activity_id`),
  KEY `uid` (`pc_uid`,`activity_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for alarm
-- ----------------------------
DROP TABLE IF EXISTS `alarm`;
CREATE TABLE `alarm` (
  `type` int(11) NOT NULL DEFAULT '0',
  `main` int(11) NOT NULL DEFAULT '0',
  `sub` int(11) NOT NULL DEFAULT '0',
  `content` text NOT NULL,
  `time` datetime NOT NULL DEFAULT '2010-01-01 08:00:00'
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for arena
-- ----------------------------
DROP TABLE IF EXISTS `arena`;
CREATE TABLE `arena` (
  `uid` int(11) unsigned NOT NULL,
  `rank` int(11) DEFAULT '0',
  `historyMaxRank` int(11) DEFAULT '0',
  `level` smallint(5) DEFAULT '1',
  `score` int(11) DEFAULT '0',
  `historyMaxScore` int(11) DEFAULT '0',
  `fightTotal` int(11) DEFAULT '0',
  `winTotal` int(11) DEFAULT '0',
  `winStreak` int(11) DEFAULT '0',
  `historyWinStreak` int(11) DEFAULT '0',
  `fightTime` datetime DEFAULT CURRENT_TIMESTAMP,
  `defensive` varchar(255) DEFAULT '',
  `levelReward` varchar(255) DEFAULT '',
  `maxRankReward` varchar(255) DEFAULT '',
  `dailyRankReward` varchar(1000) DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for camp
-- ----------------------------
DROP TABLE IF EXISTS `camp`;
CREATE TABLE `camp` (
  `pcUid` int(11) NOT NULL,
  `phaseNum` int(11) DEFAULT '1',
  `curGridId` int(11) DEFAULT '0',
  `flagCount` int(11) DEFAULT '0',
  `stepCount` int(11) DEFAULT '0',
  `doubleLeftCount` int(11) DEFAULT '0',
  `doubleItemCount` int(11) DEFAULT '0',
  `buildBoxCount` int(11) DEFAULT '0',
  `gridInfos` varchar(255) DEFAULT '',
  `campScore` int(11) DEFAULT '0',
  `campFight` int(11) DEFAULT '0',
  `campCollection` int(11) DEFAULT '0',
  `historicalMaxCampScore` int(11) DEFAULT '0',
  `campBuildValue` int(11) DEFAULT '0',
  PRIMARY KEY (`pcUid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for camp_activity
-- ----------------------------
DROP TABLE IF EXISTS `camp_activity`;
CREATE TABLE `camp_activity` (
  `phaseNum` int(11) NOT NULL DEFAULT '0' COMMENT '期数'
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for camp_coin
-- ----------------------------
DROP TABLE IF EXISTS `camp_coin`;
CREATE TABLE `camp_coin` (
  `campId` int(11) NOT NULL DEFAULT '0',
  `grain` int(11) NOT NULL DEFAULT '0',
  `boxCount` int(11) NOT NULL DEFAULT '0',
  `buildValue` int(11) NOT NULL DEFAULT '0',
  `battleScore` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`campId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for camp_stars
-- ----------------------------
DROP TABLE IF EXISTS `camp_stars`;
CREATE TABLE `camp_stars` (
  `pc_uid` int(11) NOT NULL,
  `dragon_level` int(11) NOT NULL DEFAULT '0',
  `tiger_level` int(11) NOT NULL DEFAULT '0',
  `phoenix_level` int(11) NOT NULL DEFAULT '0',
  `tortoise_level` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`pc_uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for canoe
-- ----------------------------
DROP TABLE IF EXISTS `canoe`;
CREATE TABLE `canoe` (
  `uid` int(11) unsigned NOT NULL,
  `curDistance` int(11) NOT NULL DEFAULT '0',
  `score` int(11) NOT NULL DEFAULT '0',
  `matchRewards` varchar(100) NOT NULL DEFAULT '',
  `trainCount` smallint(6) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for carnival_boss
-- ----------------------------
DROP TABLE IF EXISTS `carnival_boss`;
CREATE TABLE `carnival_boss` (
  `uid` int(11) unsigned NOT NULL,
  `level` smallint(5) NOT NULL DEFAULT '1',
  `degree` double(6,0) NOT NULL DEFAULT '0',
  `rewardedDegree` varchar(255) NOT NULL DEFAULT '',
  `gotRankReward` smallint(5) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for carnival_mall
-- ----------------------------
DROP TABLE IF EXISTS `carnival_mall`;
CREATE TABLE `carnival_mall` (
  `uid` int(11) unsigned NOT NULL,
  `id` smallint(6) NOT NULL DEFAULT '0',
  `type` smallint(5) NOT NULL DEFAULT '0',
  `stage` smallint(5) NOT NULL DEFAULT '0',
  `buyState` smallint(5) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`,`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for carnival_recharge
-- ----------------------------
DROP TABLE IF EXISTS `carnival_recharge`;
CREATE TABLE `carnival_recharge` (
  `uid` int(11) unsigned NOT NULL,
  `accumulatePrice` float(13,2) NOT NULL DEFAULT '0.00',
  `rewards` varchar(80) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for chapter
-- ----------------------------
DROP TABLE IF EXISTS `chapter`;
CREATE TABLE `chapter` (
  `uid` int(10) NOT NULL,
  `chapterId` int(5) NOT NULL,
  `boxReward` varchar(10) NOT NULL DEFAULT '',
  `passedDungeon` varchar(100) NOT NULL DEFAULT '',
  `storyReward` varchar(100) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`,`chapterId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for character
-- ----------------------------
DROP TABLE IF EXISTS `character`;
CREATE TABLE `character` (
  `uid` int(11) unsigned NOT NULL,
  `accountName` varchar(64) NOT NULL DEFAULT 'default_account_name',
  `channelName` varchar(64) NOT NULL DEFAULT 'default',
  `charName` varchar(64) NOT NULL,
  `level` smallint(4) unsigned NOT NULL DEFAULT '1',
  `job` int(3) NOT NULL DEFAULT '1',
  `sex` int(3) NOT NULL DEFAULT '1',
  `hero` varchar(20) NOT NULL DEFAULT '0',
  `camp` int(3) NOT NULL DEFAULT '0',
  `fashionId` int(11) DEFAULT '0',
  `faceIcon` int(11) NOT NULL DEFAULT '0',
  `showFaceJpg` smallint(5) NOT NULL DEFAULT '0',
  `follower` int(11) NOT NULL DEFAULT '0',
  `main` int(11) NOT NULL DEFAULT '1',
  `sourceMain` int(11) NOT NULL DEFAULT '0',
  `gm` int(11) NOT NULL DEFAULT '0',
  `mapId` int(10) unsigned NOT NULL DEFAULT '2',
  `channel` int(11) NOT NULL DEFAULT '1',
  `posX` float NOT NULL DEFAULT '0.49',
  `posY` float NOT NULL DEFAULT '3.17',
  `bagSpace` int(11) NOT NULL DEFAULT '0',
  `shipStep` smallint(6) NOT NULL DEFAULT '0',
  `guideId` int(11) NOT NULL DEFAULT '0',
  `taskId` int(11) NOT NULL DEFAULT '0',
  `branchTaskIds` varchar(255) NOT NULL DEFAULT '',
  `mainLine` int(11) NOT NULL DEFAULT '0',
  `createdTime` datetime DEFAULT '2010-01-01 08:00:00',
  `lastLoginTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  `freezeState` int(11) NOT NULL DEFAULT '0',
  `freezeTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  `freezeReason` varchar(64) NOT NULL DEFAULT '',
  `lastRefreshTime` datetime NOT NULL,
  `lastLevelUpTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  `lastOfflineTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  `receiveOfflineCount` int(11) NOT NULL DEFAULT '0',
  `offlineMinutes` int(11) NOT NULL DEFAULT '0',
  `silenceTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  `silenceReason` varchar(64) NOT NULL DEFAULT '',
  `lastPhyRecoveryTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  `battlePower` int(11) NOT NULL DEFAULT '0',
  `hisPrestige` int(11) NOT NULL DEFAULT '0',
  `integralBossLastTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  `powerLimit` int(11) NOT NULL DEFAULT '0',
  `powerRecoryLastTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  `benefitDungeon` varchar(1000) NOT NULL DEFAULT '',
  `acroessOceanDiff` smallint(5) NOT NULL DEFAULT '0',
  `sdkUuid` varchar(64) NOT NULL DEFAULT 'default',
  `resonanceLevel` smallint(4) NOT NULL DEFAULT '0',
  `godType` int(10) NOT NULL DEFAULT '0',
  `cumulateDays` int(11) NOT NULL DEFAULT '0',
  `cumulateOnlineTime` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`),
  KEY `charName` (`charName`),
  KEY `account` (`accountName`,`channelName`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for character_extend
-- ----------------------------
DROP TABLE IF EXISTS `character_extend`;
CREATE TABLE `character_extend` (
  `uid` int(11) unsigned NOT NULL,
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for character_resource
-- ----------------------------
DROP TABLE IF EXISTS `character_resource`;
CREATE TABLE `character_resource` (
  `uid` int(11) unsigned NOT NULL,
  `exp` int(11) unsigned NOT NULL DEFAULT '0',
  `gold` int(11) unsigned NOT NULL DEFAULT '0',
  `diamond` int(11) unsigned NOT NULL DEFAULT '0',
  `soulCrystal` int(11) NOT NULL DEFAULT '0',
  `passcardExp` int(11) NOT NULL DEFAULT '0',
  `soulPower` int(11) NOT NULL DEFAULT '0',
  `soulDust` int(11) NOT NULL DEFAULT '0',
  `soulBreath` int(11) NOT NULL DEFAULT '0',
  `friendlyHeart` int(11) NOT NULL,
  `arenaCoin` int(11) NOT NULL DEFAULT '0',
  `secretAreaCoin` int(11) NOT NULL DEFAULT '0',
  `spaceTimePower` int(11) NOT NULL DEFAULT '0',
  `smeltCoin` int(11) NOT NULL DEFAULT '0',
  `militaryCoin` int(11) NOT NULL DEFAULT '0',
  `sotoCoin` int(11) NOT NULL DEFAULT '0',
  `resonanceCrystal` int(11) NOT NULL DEFAULT '0',
  `shellCoin` int(11) NOT NULL,
  `activityCoin` int(11) NOT NULL DEFAULT '0',
  `campCoin` int(11) NOT NULL DEFAULT '0',
  `equipReturnItem` int(11) NOT NULL DEFAULT '0',
  `equipReturnGold` int(11) NOT NULL DEFAULT '0',
  `travelAffinity` int(11) DEFAULT '0',
  `crossChallengeCoin` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for cross_battle
-- ----------------------------
DROP TABLE IF EXISTS `cross_battle`;
CREATE TABLE `cross_battle` (
  `uid` int(11) unsigned NOT NULL,
  `rank` int(11) DEFAULT '0',
  `historyMaxRank` smallint(5) DEFAULT '0',
  `level` smallint(5) DEFAULT '1',
  `star` smallint(5) DEFAULT '0',
  `timeKey` smallint(5) DEFAULT '0',
  `historyMaxStar` smallint(5) DEFAULT '0',
  `fightTotal` int(11) DEFAULT '0',
  `winTotal` int(11) DEFAULT '0',
  `winStreak` int(11) DEFAULT '0',
  `historyWinStreak` int(11) DEFAULT '0',
  `activeReward` smallint(2) DEFAULT '0',
  `preliminaryReward` smallint(2) DEFAULT '0',
  `serverReward` smallint(2) DEFAULT '1',
  `dailyFight` int(11) DEFAULT '0',
  `seasonFight` int(11) DEFAULT '0',
  `battleTeam` smallint(2) DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for cross_boss_counter
-- ----------------------------
DROP TABLE IF EXISTS `cross_boss_counter`;
CREATE TABLE `cross_boss_counter` (
  `uid` int(11) unsigned NOT NULL,
  `score` int(11) NOT NULL DEFAULT '0',
  `passReward` int(11) NOT NULL DEFAULT '0',
  `blessingNum` int(11) NOT NULL DEFAULT '0',
  `blessingMultiple` int(11) NOT NULL DEFAULT '1',
  `itemList` varchar(110) NOT NULL DEFAULT '',
  `hiddenWeaponNum` int(11) NOT NULL DEFAULT '0',
  `hiddenWeaponGet` int(11) NOT NULL DEFAULT '0',
  `rewardList` varchar(255) NOT NULL DEFAULT '',
  `hiddenWeaponRingNum` int(11) NOT NULL DEFAULT '0',
  `seaTreasureNum` int(11) NOT NULL DEFAULT '0',
  `seaTreasureNumRewards` varchar(255) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for cross_challenge
-- ----------------------------
DROP TABLE IF EXISTS `cross_challenge`;
CREATE TABLE `cross_challenge` (
  `uid` int(11) unsigned NOT NULL,
  `rank` int(11) DEFAULT '0',
  `historyMaxRank` smallint(5) DEFAULT '0',
  `level` smallint(5) DEFAULT '1',
  `star` smallint(5) DEFAULT '0',
  `timeKey` smallint(5) DEFAULT '0',
  `historyMaxStar` smallint(5) DEFAULT '0',
  `fightTotal` int(11) DEFAULT '0',
  `winTotal` int(11) DEFAULT '0',
  `activeReward` smallint(2) DEFAULT '0',
  `preliminaryReward` smallint(2) DEFAULT '0',
  `serverReward` smallint(2) DEFAULT '1',
  `dailyFight` int(11) DEFAULT '0',
  `seasonFight` int(11) DEFAULT '0',
  `battleTeam` smallint(2) DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for cultivate_gift
-- ----------------------------
DROP TABLE IF EXISTS `cultivate_gift`;
CREATE TABLE `cultivate_gift` (
  `uid` bigint(20) unsigned NOT NULL,
  `pcUid` int(11) unsigned NOT NULL,
  `giftType` smallint(6) NOT NULL DEFAULT '0',
  `giftId` smallint(6) NOT NULL DEFAULT '0',
  `buyState` smallint(6) NOT NULL DEFAULT '0',
  `createTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  `rewards` varchar(255) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for daily_recharge
-- ----------------------------
DROP TABLE IF EXISTS `daily_recharge`;
CREATE TABLE `daily_recharge` (
  `uid` int(11) unsigned NOT NULL,
  `period` smallint(6) NOT NULL DEFAULT '0',
  `ids` varchar(100) NOT NULL DEFAULT '',
  `getStates` varchar(50) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`,`period`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for db_update
-- ----------------------------
DROP TABLE IF EXISTS `db_update`;
CREATE TABLE `db_update` (
  `id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `descript` varchar(1024) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=89 DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for delegation
-- ----------------------------
DROP TABLE IF EXISTS `delegation`;
CREATE TABLE `delegation` (
  `pcUid` int(11) NOT NULL,
  `delegationId` varchar(100) NOT NULL DEFAULT '',
  `nameId` varchar(100) NOT NULL DEFAULT '',
  `state` varchar(100) NOT NULL DEFAULT '',
  `heroId` varchar(100) NOT NULL DEFAULT '',
  `endTime` varchar(255) NOT NULL DEFAULT '',
  PRIMARY KEY (`pcUid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for diamond_rebate
-- ----------------------------
DROP TABLE IF EXISTS `diamond_rebate`;
CREATE TABLE `diamond_rebate` (
  `uid` int(11) unsigned NOT NULL,
  `consumeDiamond` int(11) NOT NULL DEFAULT '0',
  `getList` varchar(100) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for divine_love
-- ----------------------------
DROP TABLE IF EXISTS `divine_love`;
CREATE TABLE `divine_love` (
  `uid` int(11) unsigned NOT NULL,
  `type` smallint(6) NOT NULL DEFAULT '0',
  `heartNum` int(11) NOT NULL DEFAULT '0',
  `indexList` varchar(50) NOT NULL DEFAULT '',
  `rewardList` varchar(100) NOT NULL DEFAULT '',
  `cumulateRewards` varchar(255) NOT NULL DEFAULT '',
  `roundState` smallint(6) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`,`type`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for dragon_boat
-- ----------------------------
DROP TABLE IF EXISTS `dragon_boat`;
CREATE TABLE `dragon_boat` (
  `uid` int(11) unsigned NOT NULL,
  `curDistance` int(11) NOT NULL DEFAULT '0',
  `bought` smallint(5) NOT NULL DEFAULT '0',
  `freeTicketState` smallint(5) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for draw
-- ----------------------------
DROP TABLE IF EXISTS `draw`;
CREATE TABLE `draw` (
  `uid` int(11) unsigned NOT NULL,
  `heroDraw` varchar(1000) DEFAULT '',
  `heroCombo` varchar(1000) DEFAULT '',
  `constellation` varchar(1000) DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for dungeon
-- ----------------------------
DROP TABLE IF EXISTS `dungeon`;
CREATE TABLE `dungeon` (
  `uid` int(11) NOT NULL,
  `powerLimit` int(11) NOT NULL DEFAULT '0',
  `powerRecoryLastTime` int(11) NOT NULL DEFAULT '0',
  `integralBossLastTime` int(11) NOT NULL DEFAULT '0',
  `benefitDungeon` varchar(1000) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for email
-- ----------------------------
DROP TABLE IF EXISTS `email`;
CREATE TABLE `email` (
  `pc_uid` int(11) unsigned NOT NULL,
  `system_email_ids` varchar(20000) CHARACTER SET latin1 COLLATE latin1_german1_ci NOT NULL DEFAULT '|',
  PRIMARY KEY (`pc_uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ----------------------------
-- Table structure for email_items
-- ----------------------------
DROP TABLE IF EXISTS `email_items`;
CREATE TABLE `email_items` (
  `uid` bigint(20) unsigned NOT NULL,
  `owner_uid` int(11) unsigned NOT NULL,
  `email_id` int(11) unsigned NOT NULL DEFAULT '0',
  `is_read` int(1) unsigned NOT NULL DEFAULT '0',
  `is_get` int(1) NOT NULL DEFAULT '1',
  `send_time` int(11) DEFAULT '0',
  `delete_time` int(11) DEFAULT '0',
  `title` varchar(255) DEFAULT NULL,
  `from_name` varchar(255) DEFAULT NULL,
  `body` varchar(2550) DEFAULT NULL,
  `reward` varchar(255) DEFAULT NULL,
  `param` varchar(2550) DEFAULT NULL,
  PRIMARY KEY (`uid`,`owner_uid`),
  KEY `FK_items` (`owner_uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for equipment
-- ----------------------------
DROP TABLE IF EXISTS `equipment`;
CREATE TABLE `equipment` (
  `uid` bigint(20) unsigned NOT NULL,
  `ownerUid` int(11) unsigned NOT NULL,
  `typeId` int(11) unsigned NOT NULL DEFAULT '0',
  `equipHeroId` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`),
  KEY `idx_ownerUid` (`ownerUid`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for equip_slot
-- ----------------------------
DROP TABLE IF EXISTS `equip_slot`;
CREATE TABLE `equip_slot` (
  `ownerUid` int(11) NOT NULL,
  `heroId` int(11) NOT NULL,
  `headUid` bigint(20) unsigned NOT NULL DEFAULT '0',
  `headJewelUid` bigint(20) unsigned NOT NULL DEFAULT '0',
  `headInjection` smallint(5) unsigned NOT NULL DEFAULT '0',
  `headLevel` int(11) NOT NULL DEFAULT '0',
  `ringUid` bigint(20) unsigned NOT NULL DEFAULT '0',
  `ringJewelUid` bigint(20) unsigned NOT NULL DEFAULT '0',
  `ringInjection` smallint(5) unsigned NOT NULL DEFAULT '0',
  `ringLevel` int(11) NOT NULL DEFAULT '0',
  `cuffUid` bigint(20) unsigned NOT NULL DEFAULT '0',
  `cuffJewelUid` bigint(20) unsigned NOT NULL DEFAULT '0',
  `cuffInjection` smallint(5) unsigned NOT NULL DEFAULT '0',
  `cuffLevel` int(11) NOT NULL DEFAULT '0',
  `shoeUid` bigint(20) unsigned NOT NULL DEFAULT '0',
  `shoeJewelUid` bigint(20) unsigned NOT NULL DEFAULT '0',
  `shoeInjection` smallint(5) unsigned NOT NULL DEFAULT '0',
  `shoeLevel` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`ownerUid`,`heroId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for game_counter
-- ----------------------------
DROP TABLE IF EXISTS `game_counter`;
CREATE TABLE `game_counter` (
  `uid` int(11) unsigned NOT NULL,
  `GiveHeartCountBuy` smallint(5) NOT NULL DEFAULT '0',
  `TakeHeartCountBuy` smallint(5) NOT NULL DEFAULT '0',
  `CampBlessingCount` smallint(5) NOT NULL DEFAULT '0',
  `BenefitsGold` smallint(5) NOT NULL DEFAULT '0',
  `BenefitsGoldBuy` smallint(5) NOT NULL DEFAULT '0',
  `BenefitsExp` smallint(5) NOT NULL DEFAULT '0',
  `BenefitsExpBuy` smallint(5) NOT NULL DEFAULT '0',
  `BenefitsSoulPower` smallint(5) NOT NULL DEFAULT '0',
  `BenefitsSoulPowerBuy` smallint(5) NOT NULL DEFAULT '0',
  `BenefitsSoulBreath` smallint(5) NOT NULL DEFAULT '0',
  `BenefitsSoulBreathBuy` smallint(5) NOT NULL DEFAULT '0',
  `HuntingCount` smallint(5) NOT NULL DEFAULT '0',
  `HuntingBuy` smallint(5) NOT NULL DEFAULT '0',
  `IntegralBoss` smallint(5) NOT NULL DEFAULT '0',
  `IntegralBossBuy` smallint(5) NOT NULL DEFAULT '0',
  `TeamHelpCount` smallint(5) NOT NULL DEFAULT '0',
  `ChallengeCount` smallint(5) NOT NULL DEFAULT '0',
  `ChallengeCountBuy` smallint(5) NOT NULL DEFAULT '0',
  `SecretAreaSweepCount` smallint(5) NOT NULL DEFAULT '0',
  `SecretAreaSweepCountBuy` smallint(5) NOT NULL DEFAULT '0',
  `RareDrawFreeCount` smallint(5) NOT NULL DEFAULT '0',
  `TimeSpacePowerBuyCount` smallint(5) NOT NULL DEFAULT '0',
  `GodPathPowerBuyCount` smallint(5) NOT NULL DEFAULT '0',
  `Suggest` smallint(5) NOT NULL DEFAULT '0',
  `CampBuildRefreshDiceCount` smallint(5) NOT NULL DEFAULT '0',
  `CampBuildBuyDiceCount` smallint(5) NOT NULL DEFAULT '0',
  `CampBoxCount` smallint(5) NOT NULL DEFAULT '0',
  `RouletteBuyCount` smallint(5) NOT NULL DEFAULT '0',
  `BuyCampBattleNattureCount` smallint(5) NOT NULL DEFAULT '0',
  `GiveHeartCount` smallint(5) NOT NULL DEFAULT '0',
  `TakeHeartCount` smallint(5) NOT NULL DEFAULT '0',
  `AcrossOceanCount` smallint(5) NOT NULL DEFAULT '0',
  `AcrossOceanBuyCount` smallint(5) NOT NULL DEFAULT '0',
  `HeightBuyCount` smallint(5) NOT NULL DEFAULT '0',
  `DelegateCount` smallint(5) NOT NULL DEFAULT '0',
  `DelegateRefreshCount` smallint(5) NOT NULL DEFAULT '0',
  `ActionCount` smallint(5) NOT NULL DEFAULT '0',
  `ActionBuyCount` smallint(5) NOT NULL DEFAULT '0',
  `OnhookCount` smallint(5) NOT NULL DEFAULT '0',
  `OnhookBuyCount` smallint(5) NOT NULL DEFAULT '0',
  `GetContributionCount` smallint(5) NOT NULL DEFAULT '0',
  `CrossBattleCount` smallint(5) NOT NULL DEFAULT '0',
  `CrossBattleBuyCount` smallint(5) NOT NULL DEFAULT '0',
  `ThemeBossCount` smallint(5) NOT NULL DEFAULT '0',
  `ThemeBossBuyCount` smallint(5) NOT NULL DEFAULT '0',
  `AskTopRankHelp` int(11) NOT NULL DEFAULT '0',
  `CrossBossActionCount` smallint(5) NOT NULL DEFAULT '0',
  `CrossBossActionBuyCount` smallint(5) NOT NULL DEFAULT '0',
  `TipOffCount` smallint(5) NOT NULL DEFAULT '0',
  `DragonBoatTicketBuyCount` smallint(5) NOT NULL DEFAULT '0',
  `CarnivalBossCount` smallint(5) NOT NULL DEFAULT '0',
  `CarnivalBossBuyCount` smallint(5) NOT NULL DEFAULT '0',
  `CrossChallengeCount` smallint(5) NOT NULL DEFAULT '5',
  `CrossChallengeBuyCount` smallint(5) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for game_counter_time
-- ----------------------------
DROP TABLE IF EXISTS `game_counter_time`;
CREATE TABLE `game_counter_time` (
  `uid` int(11) unsigned NOT NULL,
  `CounterTimeList` varchar(1000) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for game_level
-- ----------------------------
DROP TABLE IF EXISTS `game_level`;
CREATE TABLE `game_level` (
  `pc_uid` int(11) NOT NULL,
  `normal_story` int(11) DEFAULT '0',
  `during_normal_story` int(11) DEFAULT '0',
  `difficulty_story` int(11) DEFAULT '0',
  `during_difficulty_story` int(11) DEFAULT '0',
  `get_story_reward` varchar(255) DEFAULT '',
  `one_piece` int(11) DEFAULT '0',
  `get_contribution_reward` varchar(255) DEFAULT '',
  PRIMARY KEY (`pc_uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for garden
-- ----------------------------
DROP TABLE IF EXISTS `garden`;
CREATE TABLE `garden` (
  `uid` int(11) NOT NULL,
  `score` int(11) NOT NULL DEFAULT '0',
  `seedInfo` varchar(500) NOT NULL DEFAULT '',
  `scoreReward` varchar(500) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for gift_code_list
-- ----------------------------
DROP TABLE IF EXISTS `gift_code_list`;
CREATE TABLE `gift_code_list` (
  `code_string` varchar(30) NOT NULL,
  `use_pc` int(11) DEFAULT '0',
  PRIMARY KEY (`code_string`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for gift_code_same_mode
-- ----------------------------
DROP TABLE IF EXISTS `gift_code_same_mode`;
CREATE TABLE `gift_code_same_mode` (
  `codeString` varchar(30) NOT NULL DEFAULT '',
  `pcUid` int(11) NOT NULL DEFAULT '0',
  `codeMode` smallint(6) NOT NULL DEFAULT '0',
  PRIMARY KEY (`codeString`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for gift_code_use
-- ----------------------------
DROP TABLE IF EXISTS `gift_code_use`;
CREATE TABLE `gift_code_use` (
  `pc_uid` int(11) unsigned NOT NULL,
  `code_id` int(11) unsigned NOT NULL,
  `code_mode` int(11) NOT NULL DEFAULT '0',
  `sub_code` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`pc_uid`,`code_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for gift_code_use_count
-- ----------------------------
DROP TABLE IF EXISTS `gift_code_use_count`;
CREATE TABLE `gift_code_use_count` (
  `codeId` int(11) NOT NULL DEFAULT '0',
  `totalUseCount` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`codeId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for god_path
-- ----------------------------
DROP TABLE IF EXISTS `god_path`;
CREATE TABLE `god_path` (
  `uid` int(11) NOT NULL,
  `heroId` int(11) NOT NULL,
  `stage` int(11) NOT NULL DEFAULT '0',
  `affinity` int(11) NOT NULL DEFAULT '0',
  `currStageState` smallint(5) NOT NULL DEFAULT '0',
  `huntingCount` smallint(5) NOT NULL DEFAULT '0',
  `secretAreaTier` smallint(5) NOT NULL DEFAULT '0',
  `assignFight` int(1) NOT NULL DEFAULT '0',
  `sevenFightStage` smallint(5) NOT NULL DEFAULT '0',
  `sevenFightState` smallint(5) NOT NULL DEFAULT '0',
  `sevenFightWinCount` smallint(5) NOT NULL DEFAULT '0',
  `trainBodyHP` int(11) NOT NULL DEFAULT '0',
  `trainBodyStage` int(11) NOT NULL,
  `sevenFightHP` int(11) NOT NULL DEFAULT '0',
  `trainBodyBuy` int(1) NOT NULL DEFAULT '0',
  `heartDailyCount` smallint(5) NOT NULL DEFAULT '0',
  `heartBuyCount` smallint(5) NOT NULL DEFAULT '0',
  `heartUseCount` smallint(5) NOT NULL DEFAULT '0',
  `heartCurrentValue` int(11) NOT NULL DEFAULT '0',
  `heartState` smallint(2) NOT NULL DEFAULT '0',
  `heartRewards` varchar(255) NOT NULL DEFAULT '0',
  `tridentBuyCount` smallint(5) NOT NULL DEFAULT '0',
  `tridentUseCount` smallint(5) NOT NULL DEFAULT '0',
  `tridentCurrentValue` smallint(5) NOT NULL DEFAULT '0',
  `tridentState` smallint(2) NOT NULL DEFAULT '0',
  `acroessOceanPuzzle` varchar(100) NOT NULL DEFAULT '0',
  `heightGridIndex` smallint(5) NOT NULL DEFAULT '0',
  `heightResCount` int(11) NOT NULL DEFAULT '0',
  `heightAction` varchar(20) NOT NULL DEFAULT '0',
  `heightBought` int(1) NOT NULL DEFAULT '0',
  `heightReward` varchar(50) NOT NULL DEFAULT '0',
  `heightExtraReward` varchar(50) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`,`heroId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for hero
-- ----------------------------
DROP TABLE IF EXISTS `hero`;
CREATE TABLE `hero` (
  `owner_uid` int(11) unsigned NOT NULL,
  `hero_id` int(11) unsigned NOT NULL,
  `equip_index` smallint(6) NOT NULL DEFAULT '0',
  `state` smallint(6) NOT NULL DEFAULT '0',
  `level` smallint(6) NOT NULL DEFAULT '1',
  `exp` int(11) NOT NULL DEFAULT '0',
  `awaken_level` smallint(6) NOT NULL DEFAULT '-1',
  `title_level` smallint(6) NOT NULL DEFAULT '0',
  `steps_level` smallint(6) NOT NULL DEFAULT '0',
  `strength` smallint(6) NOT NULL DEFAULT '0',
  `physical` smallint(6) NOT NULL DEFAULT '0',
  `agility` smallint(6) NOT NULL DEFAULT '0',
  `outburst` smallint(6) NOT NULL DEFAULT '0',
  `isGod` int(1) NOT NULL DEFAULT '0',
  `resonance_index` smallint(6) NOT NULL DEFAULT '0',
  `soul_skill_level` smallint(6) NOT NULL DEFAULT '0',
  `defensive_queue_num` smallint(6) NOT NULL DEFAULT '0',
  `defensive_position_num` smallint(6) NOT NULL DEFAULT '0',
  `cross_queue_num` smallint(6) NOT NULL DEFAULT '0',
  `cross_position_num` smallint(6) NOT NULL DEFAULT '0',
  `theme_queue_num` smallint(6) NOT NULL DEFAULT '0',
  `theme_position_num` smallint(6) NOT NULL DEFAULT '0',
  `cross_boss_queue_num` smallint(6) NOT NULL DEFAULT '0',
  `cross_boss_position_num` smallint(6) DEFAULT '0',
  `carnival_boss_queue_num` smallint(6) NOT NULL DEFAULT '0',
  `carnival_boss_position_num` smallint(6) NOT NULL DEFAULT '0',
  `cross_challenge_queue_num` smallint(6) NOT NULL DEFAULT '0',
  `cross_challenge_position_num` smallint(6) NOT NULL DEFAULT '0',
  PRIMARY KEY (`owner_uid`,`hero_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for hero_cross_pos
-- ----------------------------
DROP TABLE IF EXISTS `hero_cross_pos`;
CREATE TABLE `hero_cross_pos` (
  `uid` int(10) unsigned NOT NULL,
  `hero` int(11) NOT NULL,
  `queueId` int(11) NOT NULL,
  `posId` int(11) NOT NULL,
  PRIMARY KEY (`uid`,`hero`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for hero_days_rewards
-- ----------------------------
DROP TABLE IF EXISTS `hero_days_rewards`;
CREATE TABLE `hero_days_rewards` (
  `uid` int(11) unsigned NOT NULL,
  `period` smallint(6) NOT NULL DEFAULT '0',
  `rewards` varchar(50) NOT NULL DEFAULT '',
  `heroGetTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  PRIMARY KEY (`uid`,`period`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for hero_god
-- ----------------------------
DROP TABLE IF EXISTS `hero_god`;
CREATE TABLE `hero_god` (
  `uid` int(10) NOT NULL DEFAULT '0',
  `heroId` int(10) NOT NULL,
  `godType` varchar(20) NOT NULL DEFAULT '',
  `equipGodType` int(10) NOT NULL,
  PRIMARY KEY (`uid`,`heroId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for hero_pos
-- ----------------------------
DROP TABLE IF EXISTS `hero_pos`;
CREATE TABLE `hero_pos` (
  `uid` int(10) unsigned NOT NULL,
  `hero` int(11) NOT NULL,
  `posId` int(11) NOT NULL,
  PRIMARY KEY (`uid`,`hero`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for hero_travel
-- ----------------------------
DROP TABLE IF EXISTS `hero_travel`;
CREATE TABLE `hero_travel` (
  `uid` int(11) NOT NULL,
  `heroId` int(11) NOT NULL,
  `slot` int(2) DEFAULT '0',
  `startTime` int(11) NOT NULL DEFAULT '0',
  `level` smallint(5) NOT NULL DEFAULT '0',
  `affinity` int(11) NOT NULL DEFAULT '0',
  `travel` varchar(1000) DEFAULT '',
  `card` varchar(500) DEFAULT '',
  `shop` varchar(50) NOT NULL DEFAULT '',
  `buy` varchar(50) NOT NULL DEFAULT '',
  `soulBoneList` varchar(1000) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`,`heroId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for hidden_weapon
-- ----------------------------
DROP TABLE IF EXISTS `hidden_weapon`;
CREATE TABLE `hidden_weapon` (
  `uid` bigint(20) unsigned NOT NULL,
  `ownerUid` int(11) NOT NULL DEFAULT '0',
  `typeId` int(11) NOT NULL DEFAULT '0',
  `star` smallint(3) NOT NULL DEFAULT '0',
  `level` smallint(5) NOT NULL DEFAULT '0',
  `needStar` int(1) NOT NULL DEFAULT '0',
  `wash` varchar(50) NOT NULL DEFAULT '',
  `equipHeroId` smallint(5) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`),
  KEY `uid` (`uid`),
  KEY `uid_ownerUid` (`uid`,`ownerUid`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ----------------------------
-- Table structure for hunting
-- ----------------------------
DROP TABLE IF EXISTS `hunting`;
CREATE TABLE `hunting` (
  `uid` int(11) NOT NULL,
  `research` int(11) NOT NULL DEFAULT '0',
  `info` varchar(120) NOT NULL DEFAULT '',
  `activityUnlock` varchar(400) NOT NULL DEFAULT '',
  `activityPassed` varchar(400) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for islandhigh
-- ----------------------------
DROP TABLE IF EXISTS `islandhigh`;
CREATE TABLE `islandhigh` (
  `uid` int(11) NOT NULL,
  `gridIndex` int(11) NOT NULL DEFAULT '0',
  `stageReward` varchar(150) NOT NULL DEFAULT '',
  `totalReward` varchar(150) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ----------------------------
-- Table structure for island_challenge
-- ----------------------------
DROP TABLE IF EXISTS `island_challenge`;
CREATE TABLE `island_challenge` (
  `uid` int(11) NOT NULL,
  `period` int(11) NOT NULL DEFAULT '0',
  `nodeId` int(11) NOT NULL DEFAULT '1',
  `id` int(11) NOT NULL DEFAULT '0',
  `startTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  `battlePower` int(11) NOT NULL DEFAULT '0',
  `heroLevel` int(11) NOT NULL DEFAULT '0',
  `task` varchar(800) NOT NULL DEFAULT '',
  `reward` varchar(200) NOT NULL DEFAULT '',
  `heroPos` varchar(200) NOT NULL DEFAULT '',
  `heroHp` varchar(200) NOT NULL DEFAULT '',
  `monsterHp` varchar(500) NOT NULL DEFAULT '',
  `deadHero` varchar(300) NOT NULL DEFAULT '',
  `shop` varchar(50) NOT NULL DEFAULT '',
  `reviveCount` int(11) NOT NULL DEFAULT '0',
  `skillEnergy` varchar(1000) NOT NULL DEFAULT '',
  `soulBoneList` varchar(1000) NOT NULL DEFAULT '',
  `winInfo` varchar(100) NOT NULL DEFAULT '',
  `nodeRewarded` int(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for island_high_gift
-- ----------------------------
DROP TABLE IF EXISTS `island_high_gift`;
CREATE TABLE `island_high_gift` (
  `uid` int(11) unsigned NOT NULL,
  `subType` smallint(5) NOT NULL DEFAULT '1',
  `rechargeIds` varchar(100) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`,`subType`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for items
-- ----------------------------
DROP TABLE IF EXISTS `items`;
CREATE TABLE `items` (
  `uid` bigint(20) unsigned NOT NULL,
  `ownerUid` int(11) unsigned NOT NULL,
  `typeId` int(11) unsigned NOT NULL DEFAULT '0',
  `equipIndex` int(11) NOT NULL DEFAULT '0',
  `pileNum` int(11) unsigned NOT NULL DEFAULT '1',
  `generateTime` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`),
  KEY `idx_ownerUid` (`ownerUid`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for items_chatframe
-- ----------------------------
DROP TABLE IF EXISTS `items_chatframe`;
CREATE TABLE `items_chatframe` (
  `uid` bigint(20) unsigned NOT NULL,
  `ownerUid` int(11) unsigned NOT NULL,
  `typeId` int(11) unsigned NOT NULL,
  `pileNum` int(11) unsigned NOT NULL DEFAULT '1',
  `activateState` smallint(6) unsigned NOT NULL DEFAULT '0',
  `generateTime` int(11) unsigned NOT NULL,
  `newObtain` smallint(6) NOT NULL DEFAULT '1',
  PRIMARY KEY (`uid`),
  KEY `idx_ownerUid` (`ownerUid`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for items_faceframe
-- ----------------------------
DROP TABLE IF EXISTS `items_faceframe`;
CREATE TABLE `items_faceframe` (
  `uid` bigint(20) unsigned NOT NULL,
  `ownerUid` int(11) unsigned NOT NULL,
  `typeId` int(11) unsigned NOT NULL,
  `pileNum` int(11) unsigned NOT NULL DEFAULT '1',
  `activateState` smallint(6) unsigned NOT NULL DEFAULT '0',
  `generateTime` int(11) unsigned NOT NULL,
  PRIMARY KEY (`uid`),
  KEY `idx_ownerUid` (`ownerUid`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for items_fashion
-- ----------------------------
DROP TABLE IF EXISTS `items_fashion`;
CREATE TABLE `items_fashion` (
  `uid` bigint(20) unsigned NOT NULL,
  `ownerUid` int(11) unsigned NOT NULL,
  `typeId` int(11) unsigned NOT NULL,
  `pileNum` int(11) unsigned NOT NULL DEFAULT '1',
  `activateState` int(6) unsigned NOT NULL DEFAULT '0',
  `generateTime` int(11) unsigned NOT NULL,
  PRIMARY KEY (`uid`),
  KEY `idx_ownerUid` (`ownerUid`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for items_herofragment
-- ----------------------------
DROP TABLE IF EXISTS `items_herofragment`;
CREATE TABLE `items_herofragment` (
  `uid` bigint(20) unsigned NOT NULL,
  `ownerUid` int(11) unsigned NOT NULL,
  `typeId` int(11) unsigned NOT NULL,
  `pileNum` int(11) unsigned NOT NULL DEFAULT '1',
  PRIMARY KEY (`uid`),
  KEY `idx_ownerUid` (`ownerUid`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for limit_time_gift
-- ----------------------------
DROP TABLE IF EXISTS `limit_time_gift`;
CREATE TABLE `limit_time_gift` (
  `uid` bigint(20) unsigned NOT NULL,
  `pcUid` int(11) unsigned NOT NULL,
  `giftItemId` int(11) NOT NULL DEFAULT '0',
  `buyCount` smallint(6) NOT NULL DEFAULT '0',
  `startTime` varchar(100) NOT NULL DEFAULT '',
  `rewards` varchar(200) NOT NULL DEFAULT '',
  `isSdkGift` smallint(5) NOT NULL DEFAULT '0',
  `dataBox` varchar(1000) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for lucky_flip_card
-- ----------------------------
DROP TABLE IF EXISTS `lucky_flip_card`;
CREATE TABLE `lucky_flip_card` (
  `uid` int(11) unsigned NOT NULL,
  `period` smallint(6) NOT NULL DEFAULT '0',
  `rechargeIds` varchar(100) NOT NULL DEFAULT '',
  `randRewards` varchar(100) NOT NULL DEFAULT '',
  `cumulateRewards` varchar(100) NOT NULL DEFAULT '',
  `round` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`,`period`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for main_battle_queue
-- ----------------------------
DROP TABLE IF EXISTS `main_battle_queue`;
CREATE TABLE `main_battle_queue` (
  `uid` int(11) unsigned NOT NULL,
  `queueNum` smallint(5) NOT NULL DEFAULT '0',
  `queueName` varchar(64) NOT NULL DEFAULT '',
  `battleState` smallint(5) NOT NULL DEFAULT '0',
  `heroPos` varchar(100) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`,`queueNum`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for mid_autumn
-- ----------------------------
DROP TABLE IF EXISTS `mid_autumn`;
CREATE TABLE `mid_autumn` (
  `uid` int(11) unsigned NOT NULL,
  `score` int(11) NOT NULL DEFAULT '0',
  `curDiscount` smallint(5) NOT NULL DEFAULT '0',
  `freeUsed` int(1) NOT NULL DEFAULT '0',
  `curSpecialDiscountRatio` smallint(6) NOT NULL DEFAULT '0',
  `scoreRewards` varchar(100) NOT NULL DEFAULT '',
  `itemExchangeCounts` varchar(100) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for new_server_promotion
-- ----------------------------
DROP TABLE IF EXISTS `new_server_promotion`;
CREATE TABLE `new_server_promotion` (
  `uid` int(11) unsigned NOT NULL,
  `period` smallint(6) NOT NULL DEFAULT '0',
  `ids` varchar(100) NOT NULL DEFAULT '',
  `getStates` varchar(50) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`,`period`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for nine_test
-- ----------------------------
DROP TABLE IF EXISTS `nine_test`;
CREATE TABLE `nine_test` (
  `uid` int(11) unsigned NOT NULL,
  `score` int(11) NOT NULL DEFAULT '0',
  `curRewards` varchar(100) NOT NULL DEFAULT '',
  `indexRewards` varchar(100) NOT NULL DEFAULT '',
  `scoreRewards` varchar(100) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for onhook
-- ----------------------------
DROP TABLE IF EXISTS `onhook`;
CREATE TABLE `onhook` (
  `uid` int(11) NOT NULL,
  `tireId` int(11) NOT NULL DEFAULT '0',
  `lastRewardTime` datetime NOT NULL DEFAULT '2020-01-01 08:00:00',
  `lastLookTime` int(11) NOT NULL DEFAULT '0',
  `lastRandomTime` int(11) NOT NULL DEFAULT '0',
  `randomReward` varchar(5000) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for passcard
-- ----------------------------
DROP TABLE IF EXISTS `passcard`;
CREATE TABLE `passcard` (
  `uid` int(10) unsigned NOT NULL,
  `passcardLevelReward` varchar(2048) NOT NULL DEFAULT '',
  `passcardSuperLevelReward` varchar(2048) NOT NULL DEFAULT '',
  `passcardDailyRewardTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  `passcard` varchar(255) NOT NULL DEFAULT '',
  `passcardLevel` int(11) NOT NULL DEFAULT '1',
  `period` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for pet
-- ----------------------------
DROP TABLE IF EXISTS `pet`;
CREATE TABLE `pet` (
  `ownerUid` int(11) unsigned NOT NULL DEFAULT '0',
  `petId` int(11) unsigned NOT NULL DEFAULT '0',
  `pileNum` int(11) unsigned NOT NULL DEFAULT '1',
  `summonState` smallint(6) NOT NULL DEFAULT '0' COMMENT '1为召唤状态，0为未召唤',
  `PRO_GRO_VAL` int(32) NOT NULL DEFAULT '0',
  `PRO_POW` int(32) NOT NULL DEFAULT '0',
  `PRO_CON` int(32) NOT NULL DEFAULT '0',
  `PRO_EXP` int(32) NOT NULL DEFAULT '0',
  `PRO_AGI` int(32) NOT NULL DEFAULT '0',
  `PRO_HP` int(32) NOT NULL DEFAULT '0',
  PRIMARY KEY (`ownerUid`,`petId`),
  KEY `idx_ownerUid` (`ownerUid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for petty_gift
-- ----------------------------
DROP TABLE IF EXISTS `petty_gift`;
CREATE TABLE `petty_gift` (
  `pcUid` int(11) unsigned NOT NULL,
  `giftId` smallint(6) NOT NULL DEFAULT '0',
  `type` smallint(6) NOT NULL DEFAULT '0',
  `buyState` smallint(6) NOT NULL DEFAULT '0',
  `createTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  `refreshTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  `rewards` varchar(100) NOT NULL DEFAULT '',
  `curFlag` smallint(6) NOT NULL DEFAULT '0',
  PRIMARY KEY (`pcUid`,`giftId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for pet_mount
-- ----------------------------
DROP TABLE IF EXISTS `pet_mount`;
CREATE TABLE `pet_mount` (
  `pc_uid` int(11) NOT NULL,
  `type_id` int(11) NOT NULL,
  `equip_index` int(11) DEFAULT '-1',
  `level` int(11) DEFAULT '1',
  PRIMARY KEY (`pc_uid`,`type_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for push_figure
-- ----------------------------
DROP TABLE IF EXISTS `push_figure`;
CREATE TABLE `push_figure` (
  `uid` int(10) NOT NULL,
  `id` int(11) NOT NULL DEFAULT '0',
  `status` int(2) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for rank_reward
-- ----------------------------
DROP TABLE IF EXISTS `rank_reward`;
CREATE TABLE `rank_reward` (
  `uid` int(11) NOT NULL,
  `rewardId` int(11) NOT NULL,
  PRIMARY KEY (`uid`,`rewardId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for recharge
-- ----------------------------
DROP TABLE IF EXISTS `recharge`;
CREATE TABLE `recharge` (
  `pc_uid` int(11) NOT NULL,
  `accumulate_total` int(11) DEFAULT '0',
  `accumulate_current` int(11) DEFAULT '0',
  `accumulate_daily` int(11) DEFAULT '0',
  `accumulate_price` float(11,2) DEFAULT '0.00',
  `accumulate_money` float(11,2) DEFAULT '0.00',
  `first` int(11) DEFAULT '-1',
  `rewards` varchar(10000) NOT NULL DEFAULT '',
  `products` varchar(10000) NOT NULL DEFAULT '',
  `monthCardTime` int(11) NOT NULL DEFAULT '0',
  `monthCardState` smallint(6) NOT NULL DEFAULT '0',
  `superMonthCardTime` int(11) NOT NULL DEFAULT '0',
  `superMonthCardState` smallint(6) NOT NULL DEFAULT '0',
  `seasonCardTime` int(11) NOT NULL DEFAULT '0',
  `seasonCardState` smallint(6) NOT NULL DEFAULT '0',
  `weekCardStart` int(11) NOT NULL DEFAULT '0',
  `weekCardEnd` int(11) NOT NULL DEFAULT '0',
  `growthFund` int(4) NOT NULL DEFAULT '0',
  `accumulateOnceMaxMoney` int(10) NOT NULL DEFAULT '0',
  `lastCommonRechargeTime` float(11,2) NOT NULL DEFAULT '0.00',
  `accumulateRechargeRewards` varchar(80) NOT NULL DEFAULT '',
  `newGiftScore` int(11) NOT NULL DEFAULT '0',
  `newGiftRewards` varchar(255) NOT NULL DEFAULT '',
  `payCount` smallint(6) NOT NULL DEFAULT '0',
  PRIMARY KEY (`pc_uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for recharge_gift
-- ----------------------------
DROP TABLE IF EXISTS `recharge_gift`;
CREATE TABLE `recharge_gift` (
  `uid` int(11) unsigned NOT NULL,
  `giftType` int(6) NOT NULL DEFAULT '0',
  `giftItemId` varchar(2000) NOT NULL DEFAULT '',
  `buyCount` varchar(1000) NOT NULL DEFAULT '',
  `curBuyCount` varchar(400) NOT NULL DEFAULT '',
  `doubleFlag` varchar(400) NOT NULL DEFAULT '',
  `discount` varchar(400) NOT NULL,
  PRIMARY KEY (`uid`,`giftType`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for recharge_history
-- ----------------------------
DROP TABLE IF EXISTS `recharge_history`;
CREATE TABLE `recharge_history` (
  `orderId` bigint(20) NOT NULL,
  `uid` int(11) NOT NULL,
  `orderInfo` varchar(255) DEFAULT '',
  `productId` int(11) DEFAULT '0',
  `money` float(11,2) DEFAULT '0.00',
  `way` int(2) DEFAULT '0',
  `isDelete` int(2) DEFAULT '0',
  `createState` int(2) DEFAULT '0',
  `makeState` int(2) DEFAULT '0',
  `getState` int(2) DEFAULT '0',
  `createTime` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `makeTime` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `getTime` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `payCurrency` varchar(255) DEFAULT '',
  `payMode` varchar(20) DEFAULT '',
  PRIMARY KEY (`orderId`),
  KEY `uid` (`uid`),
  KEY `order` (`uid`,`orderInfo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for recommend_gift
-- ----------------------------
DROP TABLE IF EXISTS `recommend_gift`;
CREATE TABLE `recommend_gift` (
  `id` bigint(20) NOT NULL AUTO_INCREMENT,
  `role_id` int(11) NOT NULL,
  `action` int(11) NOT NULL,
  `giftid` int(11) NOT NULL,
  `ds` date NOT NULL DEFAULT '2021-08-25',
  `timestemp` timestamp NOT NULL DEFAULT '2021-08-25 10:00:00' ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `role_id` (`role_id`) USING BTREE,
  KEY `action` (`action`) USING BTREE,
  KEY `giftid` (`giftid`) USING BTREE
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------
-- Table structure for roulette
-- ----------------------------
DROP TABLE IF EXISTS `roulette`;
CREATE TABLE `roulette` (
  `uid` int(11) NOT NULL,
  `score` int(11) NOT NULL DEFAULT '0',
  `idList` varchar(100) NOT NULL DEFAULT '',
  `rewardList` varchar(50) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ----------------------------
-- Table structure for secret_area
-- ----------------------------
DROP TABLE IF EXISTS `secret_area`;
CREATE TABLE `secret_area` (
  `uid` int(11) NOT NULL,
  `secretAreaId` smallint(5) NOT NULL DEFAULT '0',
  `state` smallint(4) NOT NULL DEFAULT '0',
  `passTime` float(8,0) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for sensitive_word
-- ----------------------------
DROP TABLE IF EXISTS `sensitive_word`;
CREATE TABLE `sensitive_word` (
  `content` varchar(32) CHARACTER SET utf8mb4 NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for server_contribution
-- ----------------------------
DROP TABLE IF EXISTS `server_contribution`;
CREATE TABLE `server_contribution` (
  `id` int(11) unsigned NOT NULL,
  `phaseNum` int(11) NOT NULL DEFAULT '0',
  `currentValue` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for shop
-- ----------------------------
DROP TABLE IF EXISTS `shop`;
CREATE TABLE `shop` (
  `uid` int(11) unsigned NOT NULL,
  `shopType` int(6) NOT NULL DEFAULT '0',
  `itemId` varchar(200) NOT NULL DEFAULT '',
  `buyCount` varchar(100) NOT NULL DEFAULT '',
  `freshCount` int(11) NOT NULL DEFAULT '0',
  `itemInfo` varchar(500) DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for shop_item
-- ----------------------------
DROP TABLE IF EXISTS `shop_item`;
CREATE TABLE `shop_item` (
  `uid` int(11) unsigned NOT NULL,
  `shopType` int(3) NOT NULL DEFAULT '0',
  `refreshCount` int(6) NOT NULL DEFAULT '0',
  `activityRefreshed` int(1) NOT NULL DEFAULT '0',
  `shopItemId` varchar(1000) NOT NULL DEFAULT '',
  `buyCount` varchar(1000) NOT NULL DEFAULT '',
  `itemInfo` varchar(1000) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`,`shopType`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for shrek_invitation
-- ----------------------------
DROP TABLE IF EXISTS `shrek_invitation`;
CREATE TABLE `shrek_invitation` (
  `uid` int(11) unsigned NOT NULL,
  `id` smallint(5) NOT NULL DEFAULT '0',
  `getState` smallint(5) NOT NULL DEFAULT '0',
  `getTime` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`,`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for skill
-- ----------------------------
DROP TABLE IF EXISTS `skill`;
CREATE TABLE `skill` (
  `owner_uid` int(11) unsigned NOT NULL,
  `id` int(11) unsigned NOT NULL,
  `position_0` smallint(6) NOT NULL,
  `position_1` smallint(6) NOT NULL,
  `position_2` smallint(6) NOT NULL,
  `position_3` smallint(6) NOT NULL DEFAULT '-1',
  `position_4` smallint(6) NOT NULL DEFAULT '-1',
  `level` smallint(6) NOT NULL,
  `exp` int(10) unsigned NOT NULL,
  `count` int(10) unsigned NOT NULL DEFAULT '1',
  PRIMARY KEY (`owner_uid`,`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for skill_queue
-- ----------------------------
DROP TABLE IF EXISTS `skill_queue`;
CREATE TABLE `skill_queue` (
  `owner_uid` int(11) unsigned NOT NULL,
  `name_0` varchar(30) NOT NULL DEFAULT '',
  `name_1` varchar(30) NOT NULL DEFAULT '',
  `name_2` varchar(30) NOT NULL DEFAULT '',
  `name_3` varchar(30) NOT NULL DEFAULT '',
  `name_4` varchar(30) NOT NULL DEFAULT '',
  `cur_queue` smallint(6) NOT NULL DEFAULT '0',
  PRIMARY KEY (`owner_uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for soul_bone
-- ----------------------------
DROP TABLE IF EXISTS `soul_bone`;
CREATE TABLE `soul_bone` (
  `uid` bigint(20) unsigned NOT NULL,
  `ownerUid` int(11) NOT NULL,
  `equipHeroId` int(11) NOT NULL DEFAULT '-1',
  `animalType` int(11) NOT NULL,
  `partType` int(11) NOT NULL,
  `quality` int(11) NOT NULL,
  `prefix` int(11) NOT NULL DEFAULT '0',
  `mainNatureValue` int(11) NOT NULL,
  `mainNatureType` int(11) NOT NULL,
  `additionType1` int(11) NOT NULL DEFAULT '0',
  `additionValue1` int(11) NOT NULL DEFAULT '0',
  `additionType2` int(11) NOT NULL DEFAULT '0',
  `additionValue2` int(11) NOT NULL DEFAULT '0',
  `additionType3` int(11) NOT NULL DEFAULT '0',
  `additionValue3` int(11) NOT NULL DEFAULT '0',
  `typeId` int(11) NOT NULL DEFAULT '0',
  `specId1` int(11) DEFAULT '0',
  `specId2` int(11) DEFAULT '0',
  `specId3` int(11) DEFAULT '0',
  `specId4` int(11) DEFAULT '0',
  PRIMARY KEY (`uid`),
  KEY `owner_idx` (`ownerUid`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for soul_ring
-- ----------------------------
DROP TABLE IF EXISTS `soul_ring`;
CREATE TABLE `soul_ring` (
  `uid` bigint(20) unsigned NOT NULL,
  `ownerUid` int(11) unsigned NOT NULL,
  `typeId` int(11) unsigned NOT NULL DEFAULT '0',
  `year` int(11) NOT NULL DEFAULT '0',
  `level` int(11) NOT NULL DEFAULT '0',
  `equipHeroId` int(11) NOT NULL DEFAULT '-1',
  `absorbState` int(11) NOT NULL DEFAULT '-1',
  `position` smallint(5) NOT NULL DEFAULT '0',
  `element` smallint(5) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`),
  KEY `idx_ownerUid` (`ownerUid`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for stone_wall
-- ----------------------------
DROP TABLE IF EXISTS `stone_wall`;
CREATE TABLE `stone_wall` (
  `uid` int(11) unsigned NOT NULL,
  `type` smallint(5) NOT NULL DEFAULT '0',
  `hammerNum` int(11) NOT NULL DEFAULT '0',
  `indexInfos` varchar(600) NOT NULL DEFAULT '',
  `boxNums` varchar(100) NOT NULL DEFAULT '',
  `unlockRewards` varchar(60) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`,`type`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for task_current
-- ----------------------------
DROP TABLE IF EXISTS `task_current`;
CREATE TABLE `task_current` (
  `pc_uid` int(11) unsigned NOT NULL,
  `task_id` int(11) NOT NULL,
  `param_type` int(11) NOT NULL DEFAULT '0',
  `param_num` smallint(11) NOT NULL DEFAULT '0',
  `cur_num` smallint(11) NOT NULL DEFAULT '0',
  `time` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`pc_uid`,`task_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for task_finish_state
-- ----------------------------
DROP TABLE IF EXISTS `task_finish_state`;
CREATE TABLE `task_finish_state` (
  `uid` int(11) NOT NULL,
  `dailyFinishNum` int(11) NOT NULL DEFAULT '0',
  `dailyReward` varchar(100) NOT NULL DEFAULT '',
  `dailyRefreshTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  `weeklyFinishNum` int(11) NOT NULL DEFAULT '0',
  `weeklyReward` varchar(100) NOT NULL DEFAULT '',
  `weeklyRefreshTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  `period` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for task_passcard
-- ----------------------------
DROP TABLE IF EXISTS `task_passcard`;
CREATE TABLE `task_passcard` (
  `pc_uid` int(10) unsigned NOT NULL,
  `task_id` int(11) NOT NULL,
  `param_type` smallint(6) NOT NULL DEFAULT '0',
  `cur_num` int(11) NOT NULL DEFAULT '0',
  `time` int(11) NOT NULL DEFAULT '0',
  `rewarded` int(4) NOT NULL DEFAULT '0',
  PRIMARY KEY (`pc_uid`,`task_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for temp
-- ----------------------------
DROP TABLE IF EXISTS `temp`;
CREATE TABLE `temp` (
  `uid` int(10) NOT NULL,
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for theme_boss
-- ----------------------------
DROP TABLE IF EXISTS `theme_boss`;
CREATE TABLE `theme_boss` (
  `uid` int(11) unsigned NOT NULL,
  `period` smallint(5) NOT NULL DEFAULT '0',
  `level` smallint(5) NOT NULL DEFAULT '1',
  `degree` double(6,2) NOT NULL DEFAULT '0.00',
  `rewardedDegree` varchar(255) DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for theme_firework
-- ----------------------------
DROP TABLE IF EXISTS `theme_firework`;
CREATE TABLE `theme_firework` (
  `uid` int(11) unsigned NOT NULL,
  `score` int(11) NOT NULL DEFAULT '0',
  `highestUseCount` smallint(6) NOT NULL DEFAULT '0',
  `scoreRewards` varchar(100) NOT NULL DEFAULT '',
  `highestUseCountRewards` varchar(100) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for theme_pass
-- ----------------------------
DROP TABLE IF EXISTS `theme_pass`;
CREATE TABLE `theme_pass` (
  `uid` int(11) unsigned NOT NULL,
  `themeType` smallint(6) NOT NULL DEFAULT '0',
  `passLevel` int(11) NOT NULL DEFAULT '0',
  `exp` int(11) NOT NULL DEFAULT '0',
  `basicRewardedLevels` varchar(2048) NOT NULL DEFAULT '',
  `superRewardedLevels` varchar(2048) NOT NULL DEFAULT '',
  `bought` smallint(6) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`,`themeType`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for timing_gift
-- ----------------------------
DROP TABLE IF EXISTS `timing_gift`;
CREATE TABLE `timing_gift` (
  `Id` bigint(20) unsigned NOT NULL,
  `uid` int(11) NOT NULL,
  `productId` int(11) NOT NULL,
  `actionId` int(5) NOT NULL DEFAULT '0',
  `timingGiftType` int(11) NOT NULL,
  `buyed` int(1) NOT NULL DEFAULT '0',
  `createTime` datetime DEFAULT '2010-01-01 08:00:00',
  `buyedTime` datetime DEFAULT '2010-01-01 08:00:00',
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for title
-- ----------------------------
DROP TABLE IF EXISTS `title`;
CREATE TABLE `title` (
  `ownerUid` int(11) unsigned NOT NULL,
  `titleId` smallint(5) NOT NULL DEFAULT '0',
  `state` smallint(5) NOT NULL DEFAULT '0',
  `finishCount` int(10) NOT NULL DEFAULT '0',
  `used` int(5) NOT NULL DEFAULT '0',
  PRIMARY KEY (`ownerUid`,`titleId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for tower
-- ----------------------------
DROP TABLE IF EXISTS `tower`;
CREATE TABLE `tower` (
  `uid` int(11) NOT NULL,
  `period` int(11) NOT NULL DEFAULT '0',
  `nodeId` int(11) NOT NULL DEFAULT '1',
  `id` int(11) NOT NULL DEFAULT '0',
  `startTime` datetime NOT NULL DEFAULT '2010-01-01 08:00:00',
  `battlePower` int(11) NOT NULL DEFAULT '0',
  `heroLevel` int(11) NOT NULL DEFAULT '0',
  `task` varchar(800) NOT NULL DEFAULT '',
  `reward` varchar(200) NOT NULL DEFAULT '',
  `buff` varchar(200) NOT NULL DEFAULT '',
  `heroPos` varchar(50) NOT NULL DEFAULT '',
  `heroHp` varchar(50) NOT NULL DEFAULT '',
  `monsterHp` varchar(100) NOT NULL DEFAULT '',
  `deadHero` varchar(300) NOT NULL DEFAULT '',
  `shop` varchar(50) NOT NULL DEFAULT '',
  `reviveCount` int(11) NOT NULL DEFAULT '0',
  `skillEnergy` varchar(1000) NOT NULL DEFAULT '',
  `soulBoneList` varchar(1000) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for treasure_puzzle
-- ----------------------------
DROP TABLE IF EXISTS `treasure_puzzle`;
CREATE TABLE `treasure_puzzle` (
  `uid` int(11) unsigned NOT NULL,
  `type` smallint(6) NOT NULL DEFAULT '0',
  `puzzleInfo` varchar(500) NOT NULL DEFAULT '',
  `needRefresh` smallint(6) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`,`type`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for trident
-- ----------------------------
DROP TABLE IF EXISTS `trident`;
CREATE TABLE `trident` (
  `uid` int(11) NOT NULL,
  `pullTotalNum` int(11) NOT NULL DEFAULT '0',
  `tier` int(11) NOT NULL DEFAULT '0',
  `gotReward` varchar(200) NOT NULL DEFAULT '',
  `tierReward` int(1) NOT NULL DEFAULT '0',
  `totalGotReward` varchar(200) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ----------------------------
-- Table structure for user_growth_churn_pred_user
-- ----------------------------
DROP TABLE IF EXISTS `user_growth_churn_pred_user`;
CREATE TABLE `user_growth_churn_pred_user` (
  `id` bigint(20) unsigned NOT NULL AUTO_INCREMENT COMMENT '自增主键ID',
  `uid` varchar(25) NOT NULL DEFAULT '' COMMENT '用户id--role_id',
  `ds` date NOT NULL DEFAULT '2000-01-01' COMMENT '记录时间标识',
  `type` int(11) NOT NULL DEFAULT '0',
  `op` int(11) NOT NULL DEFAULT '0' COMMENT '操作类型，1:干预，0:不干预',
  `ctime` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '创建时间',
  `mtime` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '修改时间',
  PRIMARY KEY (`id`),
  UNIQUE KEY `ds_uid_idx` (`uid`,`ds`),
  KEY `idx_uid` (`uid`) USING BTREE,
  KEY `idx_ds_op` (`ds`,`op`) USING BTREE,
  KEY `idx_ds` (`ds`) USING BTREE,
  KEY `ix_ctime` (`ctime`) USING BTREE,
  KEY `ix_mtime` (`mtime`) USING BTREE
) ENGINE=InnoDB AUTO_INCREMENT=5250 DEFAULT CHARSET=utf8 COMMENT='用户增长_流失预测用户人群包';

-- ----------------------------
-- Table structure for vmail_recharge_order
-- ----------------------------
DROP TABLE IF EXISTS `vmail_recharge_order`;
CREATE TABLE `vmail_recharge_order` (
  `orderId` bigint(20) NOT NULL,
  `uid` int(11) NOT NULL,
  `productId` int(11) NOT NULL,
  `money` float(11,2) DEFAULT '0.00',
  `way` int(2) DEFAULT '0',
  `createTime` datetime NOT NULL,
  `num` int(11) NOT NULL DEFAULT '1',
  `comment` varchar(255) NOT NULL DEFAULT '',
  `makeState` int(1) NOT NULL DEFAULT '0',
  `makeTime` datetime NOT NULL,
  `payCurrency` varchar(255) DEFAULT '',
  PRIMARY KEY (`orderId`),
  KEY `orderId` (`orderId`) USING BTREE,
  KEY `uid` (`uid`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for warehouse_resource
-- ----------------------------
DROP TABLE IF EXISTS `warehouse_resource`;
CREATE TABLE `warehouse_resource` (
  `uid` int(11) unsigned NOT NULL,
  `gold` bigint(20) unsigned NOT NULL DEFAULT '0',
  `soulPower` bigint(20) unsigned NOT NULL DEFAULT '0',
  `soulDust` bigint(20) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for warehouse_soulring
-- ----------------------------
DROP TABLE IF EXISTS `warehouse_soulring`;
CREATE TABLE `warehouse_soulring` (
  `uid` bigint(20) unsigned NOT NULL,
  `ownerUid` int(11) unsigned NOT NULL,
  `getTime` int(11) NOT NULL DEFAULT '0',
  `rewards` varchar(100) NOT NULL DEFAULT '',
  `param` varchar(100) NOT NULL DEFAULT '',
  `getState` int(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`),
  KEY `idx_owner_state_time` (`ownerUid`,`getState`,`getTime`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for webpay_recharge_rebate
-- ----------------------------
DROP TABLE IF EXISTS `webpay_recharge_rebate`;
CREATE TABLE `webpay_recharge_rebate` (
  `uid` int(11) unsigned NOT NULL,
  `id` int(11) NOT NULL DEFAULT '1',
  `isGet` smallint(5) NOT NULL DEFAULT '0',
  `conditionCurNum` varchar(100) NOT NULL DEFAULT '',
  `payMode` smallint(5) NOT NULL DEFAULT '0',
  `money` float(11,2) NOT NULL DEFAULT '0.00',
  `loginMark` smallint(5) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`,`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for welfare
-- ----------------------------
DROP TABLE IF EXISTS `welfare`;
CREATE TABLE `welfare` (
  `pc_uid` int(11) NOT NULL,
  `first_seven_receive` int(11) DEFAULT NULL,
  `first_seven_reparation` int(11) DEFAULT NULL,
  `signing_month` int(11) DEFAULT NULL,
  `signing_receive` int(11) DEFAULT NULL,
  `signing_reparation` int(11) DEFAULT NULL,
  `level_receive` int(11) DEFAULT NULL,
  `online_day` int(11) DEFAULT NULL,
  `online_second` int(11) DEFAULT NULL,
  `online_receive` int(11) DEFAULT NULL,
  `goddess_pool` varchar(255) DEFAULT '',
  `legend_pet_state` varchar(255) DEFAULT '',
  `christmas_seven_day` int(11) DEFAULT '0',
  `christmas_seven_receive` int(11) DEFAULT '0',
  `redpacketwall_historycount` int(11) DEFAULT '0',
  `redpacketwall_openinfo` varchar(255) DEFAULT '',
  `redpacketwall_daylycount` int(11) DEFAULT '0',
  `redpacketwall_resetcount` int(11) DEFAULT '0',
  PRIMARY KEY (`pc_uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for welfare_trigger
-- ----------------------------
DROP TABLE IF EXISTS `welfare_trigger`;
CREATE TABLE `welfare_trigger` (
  `uid` int(11) unsigned NOT NULL,
  `id` int(11) NOT NULL,
  `state` int(2) NOT NULL DEFAULT '0',
  `start` int(11) NOT NULL DEFAULT '0',
  `end` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`,`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for wish_lantern
-- ----------------------------
DROP TABLE IF EXISTS `wish_lantern`;
CREATE TABLE `wish_lantern` (
  `uid` int(11) NOT NULL,
  `boxIndex` smallint(4) NOT NULL DEFAULT '0',
  `resetCount` int(11) NOT NULL DEFAULT '0',
  `lanternIndex` varchar(100) NOT NULL DEFAULT '',
  `rewardBoxIndex` varchar(100) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ----------------------------
-- Table structure for wish_pool
-- ----------------------------
DROP TABLE IF EXISTS `wish_pool`;
CREATE TABLE `wish_pool` (
  `uid` int(11) NOT NULL,
  `diamond` int(11) NOT NULL DEFAULT '0',
  `updateTime` int(11) NOT NULL DEFAULT '0',
  `stage` int(11) NOT NULL DEFAULT '1',
  `level` int(11) NOT NULL DEFAULT '0',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for wuhun_resonance
-- ----------------------------
DROP TABLE IF EXISTS `wuhun_resonance`;
CREATE TABLE `wuhun_resonance` (
  `owner_uid` int(11) unsigned NOT NULL,
  `grid_index` int(11) unsigned NOT NULL,
  `cdtime` datetime NOT NULL DEFAULT '2020-08-08 08:00:00',
  `hero_id` int(11) unsigned NOT NULL DEFAULT '0',
  `level` smallint(6) NOT NULL DEFAULT '1',
  `exp` int(11) NOT NULL DEFAULT '0',
  `awaken_level` smallint(6) NOT NULL DEFAULT '-1',
  PRIMARY KEY (`owner_uid`,`grid_index`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- ----------------------------
-- Table structure for xuan_box
-- ----------------------------
DROP TABLE IF EXISTS `xuan_box`;
CREATE TABLE `xuan_box` (
  `uid` int(11) NOT NULL,
  `lucky` int(11) NOT NULL DEFAULT '0',
  `luckySum` int(11) NOT NULL DEFAULT '0',
  `rewardList` varchar(100) NOT NULL DEFAULT '',
  PRIMARY KEY (`uid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
