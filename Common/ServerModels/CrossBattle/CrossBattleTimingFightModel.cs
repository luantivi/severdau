using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CrossBattleTimingFightModel
    {
        //0决赛 12345678赛区
        public Dictionary<int, CrossBattleGroupFightModel> List = new Dictionary<int, CrossBattleGroupFightModel>();
        public CrossBattleTiming Timing { get; set; }
        public CrossBattleGroupFightModel GetGroupFight(int group)
        {
            CrossBattleGroupFightModel fight;
            if (!List.TryGetValue(group, out fight))
            {
                fight = new CrossBattleGroupFightModel();
                fight.GroupId = group;
                List.Add(group, fight);
            }
            return fight;
        }
    }

    public class CrossBattleGroupFightModel
    {
        public Dictionary<int, CrossBattleTeamFightModel> List = new Dictionary<int, CrossBattleTeamFightModel>();
        public int GroupId { get; set; }
        public CrossBattleTeamFightModel GetGroupFight(int team)
        {
            CrossBattleTeamFightModel fight;
            if (!List.TryGetValue(team, out fight))
            {
                fight = new CrossBattleTeamFightModel();
                fight.TeamId = team;
                List.Add(team, fight);
            }
            return fight;
        }
    }

    public class CrossBattleTeamFightModel
    {
        public Dictionary<int, List<CrossBattlePlayer>> List = new Dictionary<int, List<CrossBattlePlayer>>();
        public int TeamId { get; set; }

        public void Clear()
        {
            List.Clear();
        }
        public void AddPlayer(CrossBattlePlayer item, int fightId)
        {
            List<CrossBattlePlayer> list;
            if (List.TryGetValue(fightId, out list))
            {
                list.Add(item);
            }
            else
            {
                list = new List<CrossBattlePlayer>();
                list.Add(item);
                List.Add(fightId, list);
            }
        }
    }
}
