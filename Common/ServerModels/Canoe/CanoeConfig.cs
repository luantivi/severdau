using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CanoeConfig
    {
        public int Id { get; private set; }
        public int OnceMaxDistance { get; private set; }
        public int MaxOperateCount { get; private set; }     
        public int BasicDistance { get; private set; }
        public int SpeedUpDistance { get; private set; }
        public int TicketId { get; private set; }
        public int CostTicket { get; private set; }
        public int EndSecond { get; private set; }

        private Dictionary<int, int> costDiamond;
        public Dictionary<int, int> CostDiamond { get { return costDiamond; } }

        private int totalWeight;
        private Dictionary<int, int> npcDistance;
        public Dictionary<int, int> NpcDistance { get { return npcDistance; } }

        public CanoeConfig(Data data)
        {
            Id = data.ID;
            OnceMaxDistance = data.GetInt("OnceMaxDistance");
            MaxOperateCount = data.GetInt("MaxOperateCount");
            BasicDistance = data.GetInt("BasicDistance");
            SpeedUpDistance = data.GetInt("SpeedUpDistance");
            TicketId = data.GetInt("TicketId");
            CostTicket = data.GetInt("CostTicket");
            EndSecond = data.GetInt("EndSecond");

            costDiamond = new Dictionary<int, int>();           
            string[] costDiamondArr = StringSplit.GetArray("|", data.GetString("CostDiamond"));
            string[] unitCostDiamond;
            foreach (var item in costDiamondArr)
            {
                unitCostDiamond = StringSplit.GetArray(":", item);
                costDiamond.Add(int.Parse(unitCostDiamond[0]), int.Parse(unitCostDiamond[1]));
            }

            npcDistance = new Dictionary<int, int>();
            string[] npcDistanceArr = StringSplit.GetArray("|", data.GetString("NpcDistance"));
            string[] unitNpcDistance;
            foreach (var item in npcDistanceArr)
            {
                unitNpcDistance = StringSplit.GetArray(":", item);
                int weight = int.Parse(unitNpcDistance[0]);
                totalWeight += weight;
                npcDistance.Add(totalWeight, int.Parse(unitNpcDistance[1]));
            }
        }

        public int GetCostDiamond(int curCount)//traincount+1
        {
            int cost = 0;
            foreach (var kv in costDiamond)
            {
                if (curCount >= kv.Key)
                {
                    cost = kv.Value;
                }
            }
            return cost;
        }

        public int RandNpcDistance()
        {
            int distance = 0;
            int rand = NewRAND.Next(1, totalWeight);
            int cur = 0;
            foreach (var kv in npcDistance)
            {
                if (rand > cur && rand <= kv.Key)
                {
                    distance = kv.Value;
                    break;
                }
                cur = kv.Key;
            }
            return distance;
        }
    }
}
