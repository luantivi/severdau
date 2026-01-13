
SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for treasure_flip_card
-- ----------------------------
DROP TABLE IF EXISTS `treasure_flip_card`;
CREATE TABLE `treasure_flip_card`  (
  `uid` int(11) UNSIGNED NOT NULL,
  `period` smallint(6) NOT NULL DEFAULT 0,
  `rechargeIds` varchar(100) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '',
  `randRewards` varchar(100) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '',
  `cumulateRewards` varchar(100) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '',
  `round` int(11) NOT NULL DEFAULT 0,
  `flipCardNum` int(11) NOT NULL DEFAULT 0,
  PRIMARY KEY (`uid`, `period`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8 COLLATE = utf8_general_ci ROW_FORMAT = Compact;

SET FOREIGN_KEY_CHECKS = 1;
