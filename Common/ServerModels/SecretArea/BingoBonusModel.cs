using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    /// <summary>
    /// 增益类型
    /// </summary>
    public enum BonusType
    {
        /// <summary>
        /// 道具
        /// </summary>
        Item = 1,
        /// <summary>
        /// 翻几倍
        /// </summary>
        More = 2,
    }

    public class BingoBonusModel
    {
        public int Id { get; private set; }
        public int Tire { get; private set; }
        public BonusType BonusType { get; private set; }
        public string Bonusfigure { get; private set; }
        public int Ratio { get; private set; }

        public BingoBonusModel(Data data)
        {
            Id = data.ID;
            Tire = data.GetInt("Tire");
            Ratio = data.GetInt("Ratio");
            Bonusfigure = data.GetString("Bonusfigure");
            BonusType = (BonusType)data.GetInt("BonusType");
        }
    }

    public class BonusGroup
    {
        private Dictionary<int, BingoBonusModel> items = new Dictionary<int, BingoBonusModel>();
        Dictionary<int, BingoBonusModel> Items => items;

        public BonusGroup(int tire)
        {
            Tire = tire;
        }

        public void AddBonus(BingoBonusModel model)
        {
            AllRatio += model.Ratio;
            items[model.Id] = model;
        }

        public BingoBonusModel RandomBonus()
        {
            if (items.Count == 0) return null;
            int rate = RAND.Range(0, AllRatio - 1);
            foreach (var kv in items)
            {
                if (rate < kv.Value.Ratio) return kv.Value;
                rate -= kv.Value.Ratio;
            }
            return null;
        }

        public int AllRatio { get; private set; }
        public int Tire { get; private set; }
    }
}
