using System;
using DataProperty;
using EnumerateUtility;
using System.Collections.Generic;
using System.Linq;

namespace ServerModels
{
    public class HeroGodDetailModel
    {
        public int Id { get; private set; }
        public int LevelLimit { get; private set; }
        public int GodLimit { get; private set; }
        /// <summary>
        /// 是否是准神
        /// </summary>
        public bool IsPrimaryGod { get; private set; }
        public List<ItemBasicInfo> CostItems { get; private set; }
        public DateTime OpenHeroGodTime { get; private set; }

        public HeroGodDetailModel(Data data)
        {
            BindData(data);
        }

        public void BindData(Data data)
        {
            Id = data.ID;
            LevelLimit = data.GetInt("LevelLimit");
            GodLimit = data.GetInt("GodLimit");
            IsPrimaryGod = data.GetBoolean("IsPrimaryGod");

            string timeStr = data.GetString("OpenHeroGodTime");
            if (!string.IsNullOrEmpty(timeStr))
            {
                OpenHeroGodTime = DateTime.Parse(timeStr);
            }

            CostItems = data.GetString("CostItem").Split('|').ToList().ConvertAll(x => ItemBasicInfo.Parse(x));
        }
    }
}
