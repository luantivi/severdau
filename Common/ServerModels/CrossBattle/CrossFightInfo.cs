using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CrossFightInfo
    {
        public int Id { get; set; }
        public int Player1 { get; set; }
        public int Player2 { get; set; }

        public CrossFightInfo(Data data)
        {
            Id = data.ID;
            Player1 = data.GetInt("Player1");
            Player2 = data.GetInt("Player2");

        }
    }

    public class CrossFightGroup
    {
        public int Id { get; set; }
        public int Team { get; set; }
        public int Server { get; set; }
        public int Rank { get; set; }

        public CrossFightGroup(Data data)
        {
            Id = data.ID;

            Team = data.GetInt("team");
            Server = data.GetInt("server");
            Rank = data.GetInt("rank");
        }
    }

    public class CrossFightIndex
    {
        public int Rank { get; set; }
        public int Index { get; set; }

        public int Fight1 { get; set; }
        public int Fight2 { get; set; }
        public int Fight3 { get; set; }

        public CrossFightIndex(Data data)
        {
            Index = data.ID;
            Rank = data.GetInt("rank");
            Fight1 = data.GetInt("fight1");
            Fight2 = data.GetInt("fight2");
            Fight3 = data.GetInt("fight3");
        }
    }
}
