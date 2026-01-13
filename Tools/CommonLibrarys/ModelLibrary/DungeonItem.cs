using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLibrary
{
    public class SecretAreaItem
    {
        public int Id { get; private set; }
        public int NextDungeon { get; private set; }
        public int Level { get; private set; }

        public SecretAreaItem(Data data)
        {
            Id = data.ID;
            NextDungeon = data.GetInt("NextDungeon");
            Level = data.GetInt("Level");
        }
    }

    public class PushFigureItem
    {
        public int Id { get; private set; }
        public int NextId { get; private set; }
        public int DungeonId { get; private set; }

        public PushFigureItem(Data data)
        {
            Id = data.ID;
            NextId = data.GetInt("NextId");
            DungeonId = data.GetInt("DungeonId");
        }
    }
}
