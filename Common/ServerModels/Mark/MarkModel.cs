using CommonUtility;
using DataProperty;

namespace ServerModels
{
    public class MarkModel
    {
        public int Id { get; private set; }

        public MarkType Type { get; private set; }

        public int MaxCount { get; private set; }

        public float TimeToLive { get; private set; }

        public bool DivMark { get; private set; }

        public MarkModel (Data data)
        {
            Id = data.ID;
            Type = (MarkType)data.GetInt("Type");
            MaxCount = data.GetInt("MaxCount");
            // 配置为秒 
            TimeToLive = data.GetFloat("TimeToLive");
            DivMark = data.GetBoolean("DivMark");
        }
    }
}
