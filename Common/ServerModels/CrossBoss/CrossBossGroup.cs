using DataProperty;
using EnumerateUtility;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace ServerModels
{
    public class CrossBossGroupItem
    {
        public Dictionary<int, int> CurrentSiteInfos = new Dictionary<int, int>();

        private Dictionary<int, CurrentBossSiteInfo> allSiteInfos = new Dictionary<int, CurrentBossSiteInfo>();

        public Dictionary<int, int> defenseSiteInfos = new Dictionary<int, int>();

        public void SetSiteList(Dictionary<int, CurrentBossSiteInfo> list)
        {
            allSiteInfos = list;
        }

        public bool CheckAddBuff(List<int> siteIds)
        {
            if (siteIds != null && siteIds.Count > 0)
            {
                foreach (var siteId in siteIds)
                {
                    CurrentBossSiteInfo item = GetSiteInfo(siteId);
                    if (item != null)
                    {
                        if (item.Hp <= 0)
                        {
                            //return true;
                            continue;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        return false;
                    }
                }
                return true;
            }
            else
            {
                return false;
            }
        }

        public void SetDefenseList(Dictionary<int, int> list)
        {
            defenseSiteInfos = list;
        }
        public void SetDefenser(int id, int uid)
        {
            defenseSiteInfos[id] = uid;
        }
        public int GetDefenser(int siteId)
        {
            int uid;
            defenseSiteInfos.TryGetValue(siteId, out uid);
            return uid;
        }
        public void AddSiteInfo(CurrentBossSiteInfo info)
        {
            allSiteInfos[info.Id] = info;
        }

        public void SetCurrentSite(int serverId, int id)
        {
            CurrentSiteInfos[serverId] = id;
        }

        public bool CheckHasCurrentSite(int serverId)
        {
            return CurrentSiteInfos.ContainsKey(serverId);
        }

        public CurrentBossSiteInfo GetSiteInfo(int siteId)
        {
            CurrentBossSiteInfo item;
            allSiteInfos.TryGetValue(siteId, out item);
            return item;
        }
        public int GetCurrentSite(int serverId)
        {
            int id;
            CurrentSiteInfos.TryGetValue(serverId, out id);
            return id;
        }
    }

    [DataContract]
    public class CurrentBossSiteInfo
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int Id { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public ulong Hp { get; set; }

        [DataMember(Order = 2, IsRequired = true)]
        public ulong TotalHp { get; set; }

        public CurrentBossSiteInfo()
        {
        }

        public CurrentBossSiteInfo(int id, ulong hp, ulong totalHp)
        {
            this.Id = id;
            this.Hp = hp;
            this.TotalHp = totalHp;
        }

        public void ChnageHp(ulong hp)
        {
            this.Hp = hp;
        }
    }

    public class CrossBossDungeonModel
    {
        public int Id { get; set; }

        public int Chapter { get; set; }
        public ulong MaxHp { get; set; }
        public int BuffId { get; set; }
        public int Email { get; set; }
        public int RankEmail { get; set; }
        public string Reward { get; set; }
        public string FristRankReward { get; set; }
        public CrossBossSiteType Type { get; set; }

        public List<int> BuffFrom = new List<int>();
        public List<int> DefenseTo = new List<int>();
        public List<string> RankRewards = new List<string>();
        public float GoldCoinGrowthFactor { get; private set; }
        public int GoldCoin { get; set; }
        public int MaxGold { get; set; }
        public CrossBossDungeonModel(Data data)
        {
            Id = data.ID;
            MaxHp = ulong.Parse(data.GetString("maxHp"));
            BuffFrom = data.GetIntList("buffFrom", "|");
            Chapter = data.GetInt("chapter");
            DefenseTo = data.GetIntList("defenseTo", "|");
            Type = (CrossBossSiteType)data.GetInt("nodeType");
            BuffId = data.GetInt("BuffId");

            Email = data.GetInt("Email");
            Reward = data.GetString("Rewards");
            RankEmail = data.GetInt("RankEmail");
            RankRewards = data.GetStringList("RankRewards", "|");
            FristRankReward = data.GetString("FristRankReward");
            GoldCoinGrowthFactor = data.GetFloat("GoldCoinGrowthFactor");
            GoldCoin = data.GetInt("GoldCoin");
            MaxGold = data.GetInt("MaxGold");

        }
    }
}
