using DataProperty;
using System.Collections.Generic;

namespace ServerModels
{
    public class TowerDungeonModel
    {
        public int Id { get; private set; }
        public int Difficuty { get; private set; }
        public int Weight { get; private set; }
        public Dictionary<int, int> BuffQualityWeight { get; private set; }

        public Data Data { get; private set; }

        public TowerDungeonModel(Data data)
        {
            this.Data = data;
            Id = data.ID;
            Difficuty = data.GetInt("Difficuty");
            Weight = data.GetInt("Weight");

            BuffQualityWeight = new Dictionary<int, int>();
            string[] qualityWeight = data.GetString("BuffWeight").Split('|');
            for (int i = 0; i < qualityWeight.Length; ++i)
            {
                string[] qualityAndWeight = qualityWeight[i].Split(':');
                if (qualityAndWeight.Length == 2)
                {
                    BuffQualityWeight[int.Parse(qualityAndWeight[0])] = int.Parse(qualityAndWeight[1]);
                }
            }
        }
    }
}
