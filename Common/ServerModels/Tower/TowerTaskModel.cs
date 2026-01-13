using DataProperty;
using EnumerateUtility;

namespace ServerModels
{
    public class TowerTaskModel
    {
        public int Id { get; private set; }
        public int GroupId { get; private set; }
        public int Chapter { get; private set; }
        public int ChapterNodeIndex { get; private set; }
        public int NodeId { get; private set; }
        public TowerTaskType Type { get; private set; }
        public int Difficulty { get; private set; }
        public int Quality { get; private set; }

        public Data Data { get; private set; }

        public TowerTaskModel(Data data)
        {
            this.Data = data;
            BindData(data);
        }

        private void BindData(Data data)
        {
            Id = data.ID;
            GroupId = data.GetInt("GroupId");
            Chapter = data.GetInt("Chapter");
            ChapterNodeIndex = data.GetInt("ChapterIdIndex");
            NodeId = data.GetInt("NodeId");
            Type = (TowerTaskType)data.GetInt("Type");
            Difficulty = data.GetInt("Difficuty");
            Quality = data.GetInt("Quality");
        }
    }

    public class IslandChallengeTaskModel : TowerTaskModel
    {
        public string Reward => Data.GetString("Reward");
        public IslandChallengeTaskModel(Data data) : base(data)
        {
        }
    }
}
