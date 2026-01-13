using System;
using DataProperty;

namespace ServerModels
{
    public class IslandHighRewardModel
    {
        public int Id { get; private set; }
        public int Period { get; private set; }
        public int Grid { get; private set; }
        public Data Data { get; private set; }

        public string Reward => Data.GetString("Reward");

        public IslandHighRewardModel(Data data)
        {
            this.Data = data;
            Id = data.ID;
            Period = data.GetInt("Period");
            Grid = data.GetInt("Grid");
        }
    }

    public class IslandHighRankRewardModel
    {
        public int Id { get; private set; }
        public int Period { get; private set; }
        public int Stage { get; private set; }
        public int Rank { get; private set; }
        public int EmailId { get; private set; }
        public TimeSpan RewardTime { get; private set; }
        public Data Data { get; private set; }

        public string Rewards => Data.GetString("Reward");

        public IslandHighRankRewardModel(Data data)
        {
            this.Data = data;
            Id = data.ID;
            Period = data.GetInt("Period");
            Stage = data.GetInt("Stage");
            Rank = data.GetInt("Rank");

            int day = data.GetInt("Day");
            TimeSpan span = TimeSpan.Parse(data.GetString("Time"));
            EmailId = data.GetInt("EmailId");

            RewardTime = span.Add(TimeSpan.FromDays(day));
        }
    }
}
