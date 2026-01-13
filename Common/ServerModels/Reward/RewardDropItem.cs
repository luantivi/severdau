using CommonUtility;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class RewardDropItemList
    {
        public int Id { get; set; }
        public RewardDropType type { get; set; }

        private List<RewardDropItem> list = new List<RewardDropItem>();

        public RewardDropItemList(DataProperty.Data data)
        {
            Id = data.ID;
            type = (RewardDropType)data.GetInt("Type");
            List<string> DropItem = data.GetStringList("DropItem", "|");
            foreach (var item in DropItem)
            {
                RewardDropItem info = new RewardDropItem();
                info.Init(type, item);
                list.Add(info);
            }
        }

        public RewardDropItemList(RewardDropType type, string reward)
        {
            this.type = type;
            string[] dropItem = StringSplit.GetArray("|", reward);
            foreach (var item in dropItem)
            {
                RewardDropItem info = new RewardDropItem();
                info.Init(type, item);
                list.Add(info);
            }
        }

        public List<RewardDropItem> GetDropList()
        {
            List<RewardDropItem> rewards = new List<RewardDropItem>();
            switch (type)
            {
                case RewardDropType.Fixed:
                    rewards = list;
                    break;
                case RewardDropType.Independent:
                    {
                        foreach (var item in list)
                        {
                            int i = RAND.Range(0, 10000);
                            if (i <= item.Probability)
                            {
                                //当I小于预设值时符合条件，掉落物品
                                rewards.Add(item);
                            }
                        }
                    }
                    break;
                case RewardDropType.Entirety:
                    {
                        int i = RAND.Range(0, 10000);
                        foreach (var item in list)
                        {
                            if (i > item.Probability)
                            {
                                //当I大于预设值时，不符合这个档次，查看下一档次
                                i -= item.Probability;
                                continue;
                            }
                            else
                            {
                                //当I小于预设值时符合条件，只掉落这个档次物品，之后推出循环
                                rewards.Add(item);
                                break;
                            }
                        }
                    }
                    break;
                case RewardDropType.EntiretyNew:
                    {
                        int i = RAND.Range(0, 10000);
                        foreach (var item in list)
                        {
                            if (i > item.Probability)
                            {
                                //当I大于预设值时，不符合这个档次，查看下一档次
                                continue;
                            }
                            else
                            {
                                //当I小于预设值时符合条件，只掉落这个档次物品，之后推出循环
                                rewards.Add(item);
                                break;
                            }
                        }
                    }
                    break;
                default:
                    break;
            }
            return rewards;
        }
    }

    public class RewardDropItem
    {
        public int Id { get; set; }
        public RewardType RewardType { get; set; }
        public int Num { get; set; }
        public int MaxNum { get; set; }
        public int Probability { get; set; }

        public List<string> Params = new List<string>();

        public bool HasJob { get; set; }
        public void Init(RewardDropType dropType, string itemString)
        {
            string[] attrs = StringSplit.GetArray(":", itemString);
            Id = int.Parse(attrs[0]);
            RewardType = (RewardType)int.Parse(attrs[1]);
            Num = int.Parse(attrs[2]);
            HasJob = attrs.Contains("job");

            //Params = new List<string>(attrs);
            int indexStart = 0;
            switch (dropType)
            {
                case RewardDropType.Independent:
                case RewardDropType.Entirety:
                case RewardDropType.EntiretyNew:
                    MaxNum = int.Parse(attrs[3]);
                    Probability = int.Parse(attrs[4]);
                    indexStart = 5;
                    break;
                case RewardDropType.Fixed:
                    indexStart = 3;
                    break;
                default:
                    return;
            }

            for (int i = indexStart; i < attrs.Length; i++)
            {
                if (attrs[i] == "job")
                {
                    HasJob = true;
                }
                else
                {
                    Params.Add(attrs[i]);
                }
            }
        }
    }
}
