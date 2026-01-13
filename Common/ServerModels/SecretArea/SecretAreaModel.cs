using DataProperty;

namespace ServerModels
{
    public class SecretAreaModel
    {
        public int Id { get; private set; }
        public int DungeonId { get; private set; }
        public int NextDungeonId { get; private set; }
        public int TimeOut { get; private set; }
        public bool IsBoss { get; private set; }
        public int Tire { get; private set; }
        public int Statge { get; private set; }

        public Data Data { get; private set; }

        public SecretAreaModel(Data data)
        {
            this.Data = data;
            BindData(data);
        }

        private void BindData(Data data)
        {
            Id = data.ID;
            DungeonId = data.GetInt("DungeonId");
            NextDungeonId = data.GetInt("NextDungeonId");
            TimeOut = data.GetInt("TimeOut");
            IsBoss = data.GetBoolean("IsBoss");
            Statge = data.GetInt("Statge");
            Tire = Id / 10;
        }
    }
}
