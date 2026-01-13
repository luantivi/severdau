using DataProperty;

namespace ServerModels
{
    public class GardenSeedModel
    {
        public int Id { get; }
        public int SeedId { get; }
        public int Period { get; }
        public int HarvestTime { get; }
        public int Score { get; }
        public int Diamond { get; }
        public Data Data { get; }

        public GardenSeedModel(Data data)
        {
            Data = data;
            Id = data.ID;
            Period = data.GetInt("Period");
            SeedId = data.GetInt("SeedId");
            HarvestTime = data.GetInt("HarvestTime");
            Score = data.GetInt("Score");
            Diamond = data.GetInt("Diamond");
        }
    }

    public class GardenScoreReward : ScoreReward
    {
        public GardenScoreReward(Data data) : base(data)
        {
        }
    }
}
