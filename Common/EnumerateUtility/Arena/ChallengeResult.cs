using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility
{
    public enum ChallengeResult
    {
        Lose = 0,
        Win = 1,
        Deuce = 2,
    }

    public enum ChallengeIntoType
    {
        Arena = 1,
        CrossPreliminary = 2,
        CrossFinals = 3,
        CrossFinalsTeturn = 4,
        CrossFinalsPlayer1 = 5,
        CrossFinalsPlayer2 = 6,
        CrossHeroInfo = 7,
        CampDefender = 8,
        TeamOffline = 9,
        ShowFind = 10,
        ShowNotFind = 11,
        Versus = 12,
        CrossFinalsRobot = 13,
        CrossBoss = 14,
        CrossBossReturn = 15,
        CrossBossSite = 16,
        CrossBossSiteReturn = 17,
        CrossBossSiteFight = 18,
        CrossBossSiteFightReturn = 19,
        CrossBossSiteDefenseReturn = 20,
        CrossChallengePreliminary = 21,
        CrossChallengeFinals = 22,
        CrossChallengeFinalsTeturn = 23,
        CrossChallengeFinalsPlayer1 = 24,
        CrossChallengeFinalsPlayer2 = 25,
        CrossChallengeHeroInfo = 26,
        CrossChallengeFinalsRobot = 27,
    }
}
