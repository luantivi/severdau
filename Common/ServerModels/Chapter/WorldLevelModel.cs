using DataProperty;

namespace ServerModels
{
    public class WorldLevelModel
    {
        public int Id { get; private set; }
        public int Day { get; private set; }
        public int Chapter { get; private set; }

        public void BindData(Data data)
        {
            Id = data.ID;
            Chapter = data.GetInt("Chapter");
            Day = data.GetInt("Day");
        }
    }
}
