using CommonUtility;
using DataProperty;

namespace ServerModels
{
    public class PushFigureModel
    {
        public int Id { get; private set; }
        public int NextId { get; private set; }
        public int ChapterId { get; private set; }
        public PushFigureType Type { get; private set; }
        public int TaskLimit { get; private set; }
        public int DungeonId { get; private set; }
        public Data Data { get; private set; }


        public PushFigureModel(Data data)
        {
            Data = data;
            Id = data.ID;
            NextId = data.GetInt("NextId");
            ChapterId = data.GetInt("ChapterId");
            Type = (PushFigureType)data.GetInt("Type");
            TaskLimit = data.GetInt("TaskLimit");
            DungeonId = data.GetInt("DungeonId");
        }
    }
}
