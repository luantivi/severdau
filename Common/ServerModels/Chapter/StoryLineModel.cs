using DataProperty;

namespace ServerModels
{
    public class StoryLineModel
    {
        public int Id { get; private set; }
        public int Chapter { get; private set; }
        public int TaskChain { get; private set; }
        public int TaskId { get; private set; }
        public int DungeonId { get; private set; }
        public bool HaveReward { get; private set; }

        public Data Data { get; private set; }

        public void BindData(Data data)
        {
            this.Data = data;
            Id = data.ID;
            Chapter = data.GetInt("Chapter");
            TaskChain = data.GetInt("TaskChain");
            TaskId = data.GetInt("TaskId");
            DungeonId = data.GetInt("DungeonId");
            HaveReward = !string.IsNullOrEmpty(data.GetString("Reward"));
        }

        public string GetReward()
        {
            return Data.GetString("Reward");
        }
    }
}
