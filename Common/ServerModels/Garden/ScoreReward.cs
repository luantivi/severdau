using DataProperty;

namespace ServerModels
{
    public class ScoreReward
    {
        public int Id { get; }
        public int Period { get; }
        public int Score { get; }
        public Data Data { get; }
        public ScoreReward(Data data)
        {
            Data = data;
            Id = data.ID;
            Score = data.GetInt("Score");
            Period = data.GetInt("Period");
        }
    }
}