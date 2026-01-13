using CommonUtility;
using DataProperty;

namespace ServerModels
{

    public class IslandHighGridModel
    {
        public int Id { get; private set; }
        public int Period { get; private set; }
        public int EventId { get; private set; }
        public Data Data { get; private set; }

        public string Reward => Data.GetString("Reward");

        public IslandHighGridModel(Data data)
        {
            this.Data = data;
            Id = data.ID;
            Period = data.GetInt("Period");
            EventId = data.GetInt("Event");
        }
    }

    public class IslandHighEventModel
    {
        public int Id { get; private set; }
        public HighMainEventType EventType { get; private set; }
        public int Weight { get; private set; }
        public int EventParam { get; private set; }

        public IslandHighEventModel(Data data)
        {
            Id = data.ID;
            EventType = (HighMainEventType)data.GetInt("MainEvent");
            Weight = data.GetInt("Weight");
            EventParam = data.GetInt("Param");
        }
    }
}
