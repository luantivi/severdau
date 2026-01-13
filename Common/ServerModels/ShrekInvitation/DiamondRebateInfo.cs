using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DiamondRebateInfo
    {
        public int ConsumeDiamond { get; set; }
        public List<int> GetList = new List<int>();

        public void Clear()
        {
            ConsumeDiamond = 0;
            GetList.Clear();
        }
    }

    public class DiamondRebateModel
    {
        public int Id { get; private set; }
        public int Period { get; private set; }
        public int DiamondLimit { get; private set; }
        public string Rewards { get; private set; }

        public DiamondRebateModel(Data data)
        {
            Id = data.ID;
            Period = data.GetInt("Period");
            DiamondLimit = data.GetInt("DiamondLimit");
            Rewards = data.GetString("Rewards");
        }
    }
}
