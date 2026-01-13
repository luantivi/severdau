using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels.Contribution
{
    public class ContributionModel
    {
        public int Id { get; private set; }
        public int MaxValue { get; private set; }
        public int RewardId { get; private set; }
        public List<int> RankRewardIds = new List<int>();
        public float OnhookReward { get; private set; }

        public ContributionModel(Data data)
        {
            Id = data.ID;
            MaxValue = data.GetInt("MaxValue");
            RewardId = data.GetInt("Reward");
            RankRewardIds = data.GetIntList("RankReward", "|");
            OnhookReward = data.GetFloat("OnhookReward");
            OnhookReward *= 0.01f;
        }

        public int GetRewardId(int rank)
        {
            if (rank > 0 && RankRewardIds.Count > rank)
            {
                return RankRewardIds[rank - 1];
            }
            else
            {
                return 0;
            }
        }
    }

    public class ContributionRewardModel
    {
        public int Id { get; private set; }
        public string Reward { get; private set; }

        public ContributionRewardModel(Data data)
        {
            Id = data.ID;
            Reward = data.GetString("Reward");
        }
    }
}
