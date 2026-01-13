using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility.Chat
{
    //public enum ChatType
    //{
    //    System = 1,
    //    World = 2,
    //    Guild = 3,
    //    Nearby = 4,
    //    Person = 5,
    //    Gold = 6,
    //    Silver = 7,
    //}

    public struct ChatParamType
    {
        /// <summary>
        /// 组队邀请
        /// </summary>
        public const string INVITE_TEAM_BATTLE = "InviteTeamBattle";
        /// <summary>
        /// 切磋邀请
        /// </summary>
        public const string CHALLENGE_REQUEST = "ChallengeRequest";
    }
}
