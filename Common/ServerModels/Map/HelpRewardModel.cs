using DataProperty;

namespace ServerModels
{
    public class HelpRewardModel
    {
        public int Id { get; private set; }
        public int MinLevel { get; private set; }
        public int MaxLevel { get; private set; }

        public Data Data { get; private set; }

        public HelpRewardModel(Data data)
        {
            this.Data = data;
            BindData();
        }

        private void BindData()
        {
            Data data = this.Data;
            this.Data = data;
            this.Id = data.ID;

            string levelStr = data.GetString("level");
            string[] min2MaxLevel = levelStr.Split(':');
            if (min2MaxLevel.Length == 2)
            {
                MinLevel = int.Parse(min2MaxLevel[0]);
                MaxLevel = int.Parse(min2MaxLevel[1]);
            }
        }
    }
}
