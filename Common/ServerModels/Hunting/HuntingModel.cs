using DataProperty;
using System.Collections.Generic;
using CommonUtility;

namespace ServerModels
{
    public class HuntingModel
    {
        public int Id { get; private set; }
        public int Position { get; private set; }
        public int EasyMapId { get; private set; }
        public int HardMapId { get; private set; }
        public int DevilMapId { get; private set; }
        public int ResearchLimit { get; private set; }

        public Data Data { get; private set; }

        public HuntingModel(Data data)
        {
            this.Data = data;
            BindData();
        }

        private void BindData()
        {
            Data data = this.Data;
            this.Data = data;
            this.Id = data.ID;
            this.Position = data.GetInt("Position");
            this.EasyMapId = data.GetInt("Easy");
            this.HardMapId = data.GetInt("Hard");
            this.DevilMapId = data.GetInt("Devil");
            this.ResearchLimit = data.GetInt("ResearchLimit");
        }
    }

    public class HuntingActivityModel
    {
        public int Id { get; private set; }
        public int SingleMapId { get; private set; }
        public int TeamMapId { get; private set; }

        public Data Data { get; private set; }

        public HuntingActivityModel(Data data)
        {
            this.Data = data;
            BindData();
        }

        private void BindData()
        {
            Data data = this.Data;
            this.Data = data;
            this.Id = data.ID;
            this.SingleMapId = data.GetInt("Single");
            this.TeamMapId = data.GetInt("Team");
        }
    }

    public class HuntingBuffSuitModel
    {
        public int Id => Data.ID;
        public int DungeonId { get; private set; }
        public int Week { get; private set; }
        public List<int> BuffList { get; private set; }

        public Data Data { get; private set; }

        public HuntingBuffSuitModel(Data data)
        {
            Data = data;
            Week = data.GetInt("Week");
            DungeonId = data.GetInt("DungeonId");
            BuffList = data.GetString("BuffList").ToList('|');
        }
    }

    public class HuntingIntrudeModel
    {
        public int Id => Data.ID;
        public int DungeonId { get; private set; }
        public int Weight { get; private set; }
        public List<int> BuffList { get; private set; }
        public Dictionary<int, int> JobLimit { get; private set; }

        public Data Data { get; private set; }

        public HuntingIntrudeModel(Data data)
        {
            Data = data;
            DungeonId = data.GetInt("DungeonId");
            Weight = data.GetInt("Weight");
            JobLimit = data.GetString("JobTypeLimit").GetKVPairs();

            BuffList = new List<int>();
            string[] idList = data.GetString("BuffRange").Split('|');
            for (int i = 0; i < idList.Length; i++)
            {
                string[] range = idList[i].Split('-');
                if (range.Length == 1)
                {
                    BuffList.Add(int.Parse(range[0]));
                    continue;
                }

                int min = int.Parse(range[0]);
                int max = int.Parse(range[1]);
                for (int j = min; j <= max; j++)
                {
                    BuffList.Add(j);
                }
            }
        }

        public int RandomJobLimit()
        {
            int weight = RAND.Range(0, 10000 - 1);
            foreach (KeyValuePair<int, int> pair in JobLimit)
            {
                if (weight < pair.Value) return pair.Key;
                weight -= pair.Value;
            }
            return (int)JobType.None;
        }
    }

    public class HuntingIntrudeBuffSuitModel
    {
        public int Id => Data.ID;
        public int Weight { get; private set; }
        public List<int> HeroBuffList { get; private set; }
        public List<int> MonsterBuffList { get; private set; }

        public Data Data { get; private set; }

        public HuntingIntrudeBuffSuitModel(Data data)
        {
            Data = data;
            Weight = data.GetInt("Weight");
            HeroBuffList = data.GetString("HeroBuffList").ToList('|');
            MonsterBuffList = data.GetString("MonsterBuffList").ToList('|');
        }
    }
}
