using DataProperty;

namespace ServerModels
{
    public class TowerRewardModel
    {
        public int Id => Data.ID;
        public int GroupId { get; private set; }
        public Data Data { get; private set; }

        public TowerRewardModel(Data data)
        {
            this.Data = data;
            GroupId = data.GetInt("GroupId");
        }
    }

    public class IslandChallengeRewardModel : TowerRewardModel
    {
        public IslandChallengeRewardModel(Data data) : base(data)
        {
        }
    }
}
