using DataProperty;
using EnumerateUtility.Activity;

namespace ServerModels
{
    public class TaskFinishRewardModel
    {
        public Data Data { get; private set; }

        public int Id => Data.ID;
        public string Reward => Data.GetString("Reward");
        public TaskFinishType TaskFinishType { get; private set; }
        public int Index { get; private set; }
        public int Num { get; private set; }
        public int Period { get; private set; }

        public TaskFinishRewardModel(Data data)
        {
            Data = data;
            TaskFinishType = (TaskFinishType)data.GetInt("TaskFinishType");
            Index = data.GetInt("Index");
            Num = data.GetInt("Num");
            Period = data.GetInt("Period");
        }
    }
}
