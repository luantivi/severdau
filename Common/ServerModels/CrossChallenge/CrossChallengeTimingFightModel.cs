using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CrossChallengeTimingFightModel
    {
        //0决赛 12345678赛区
        public Dictionary<int, CrossChallengeGroupFightModel> List = new Dictionary<int, CrossChallengeGroupFightModel>();
        public CrossBattleTiming Timing { get; set; }

        public CrossChallengeGroupFightModel GetGroupFight(int group)
        {
            CrossChallengeGroupFightModel fight;
            if (!List.TryGetValue(group, out fight))
            {
                fight = new CrossChallengeGroupFightModel();
                fight.GroupId = group;
                List.Add(group, fight);
            }
            return fight;
        }
    }

    public class CrossChallengeGroupFightModel
    {
        public Dictionary<int, CrossChallengeTeamFightModel> List = new Dictionary<int, CrossChallengeTeamFightModel>();
        public int GroupId { get; set; }
        public CrossChallengeTeamFightModel GetGroupFight(int team)
        {
            CrossChallengeTeamFightModel fight;
            if (!List.TryGetValue(team, out fight))
            {
                fight = new CrossChallengeTeamFightModel();
                fight.TeamId = team;
                List.Add(team, fight);
            }
            return fight;
        }
    }

    public class CrossChallengeTeamFightModel
    {
        public Dictionary<int, List<CrossChallengePlayer>> List = new Dictionary<int, List<CrossChallengePlayer>>();
        public int TeamId { get; set; }

        public void Clear()
        {
            List.Clear();
        }
        public void AddPlayer(CrossChallengePlayer item, int fightId)
        {
            List<CrossChallengePlayer> list;
            if (List.TryGetValue(fightId, out list))
            {
                list.Add(item);
            }
            else
            {
                list = new List<CrossChallengePlayer>();
                list.Add(item);
                List.Add(fightId, list);
            }
        }
    }
}
