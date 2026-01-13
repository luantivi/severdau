using DataProperty;

namespace ServerModels
{
    public class DriftExploreConfigModel
    {
        public int Id { get; private set; }
        public string Reward { get; private set; }
        public int Period { get; private set; }
        public int FinishNum { get; private set; }

        public DriftExploreConfigModel(Data data)
        {
            Id = data.ID;
            Period = data.GetInt("Period");
            Reward = data.GetString("Reward");
            FinishNum = data.GetInt("FinishNum");
        }
    }
}
