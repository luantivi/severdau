using System.Collections.Generic;
using DataProperty;

namespace ServerModels
{
    public class IslandChallengeDungeonModel
    {
        public int Id { get; private set; }
        public int Difficulty { get; private set; }
        public int Weight { get; private set; }
        public Dictionary<int, int> Dungeon2Queue { get; private set; }
        public Data Data { get; private set; }

        public IslandChallengeDungeonModel(Data data)
        {
            this.Data = data;
            Id = data.ID;
            Difficulty = data.GetInt("Difficulty");
            Weight = data.GetInt("Weight");
            List<int> DungeonList = data.GetIntList("DungeonList", "|");

            Dungeon2Queue = new Dictionary<int, int>();
            for (int i = 0; i < DungeonList.Count; i++)
            {
                Dungeon2Queue.Add(DungeonList[i], i + 1);
            }
        }
    }
}
