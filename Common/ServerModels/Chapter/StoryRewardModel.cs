using DataProperty;

namespace ServerModels
{
    public class StoryRewardModel
    {
        public int Id { get; private set; }
        public int Chapter { get; private set; }
        public int Order { get; private set; }
        public int TaskId { get; private set; }
        public Data Data { get; private set; }

        public void BindData(Data data)
        {
            this.Data = data;
            Id = data.ID;
            Chapter = data.GetInt("Chapter");
            TaskId = data.GetInt("TaskId");
            Order = data.GetInt("Order");
        }

        public string GetReward()
        {
            return Data.GetString("Reward");
        }
    }
}
