


SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for devil_training
-- ----------------------------
DROP TABLE IF EXISTS `devil_training`;
CREATE TABLE `devil_training`  (
  `uid` int(11) UNSIGNED NOT NULL,
  `type` smallint(6) NOT NULL DEFAULT 0,
  `period` smallint(6) NOT NULL DEFAULT 0,
  `firstRewards` varchar(100) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '',
  `secondRewards` varchar(100) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '',
  `thirdRewards` varchar(100) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '',
  `fourthRewards` varchar(100) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '',
  `receivePointRewards` varchar(100) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '',
  `point` int(11) NOT NULL DEFAULT 0,
  `buffId` int(11) NOT NULL DEFAULT 1,
  PRIMARY KEY (`uid`, `type`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8 COLLATE = utf8_general_ci ROW_FORMAT = Compact;

SET FOREIGN_KEY_CHECKS = 1;

INSERT INTO `db_update` (`descript`) VALUES ('20220324devil_training');

