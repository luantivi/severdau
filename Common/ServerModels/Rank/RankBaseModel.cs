using CommonUtility;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class RankBaseModel
    {
        public int Uid { get; set; }
        public int Rank { get; set; }
        public int Score { get; set; }
        public DateTime Time { get; set; }

        //public RankBaseModel(int uid, int score, int rank)
        //{
        //    Uid = uid;
        //    Score = score;
        //    Rank = rank;
        //}
    }

    public class PlayerRankModel
    {
        public RedisPlayerInfo BaseInfo { get; set; }
        public RankBaseModel RankInfo { get; set; }

        public JsonPlayerInfo JsonInfo { get; set; }

    }

    public class RankListModel
    {
        public RankBaseModel OwnerInfo { get; set; }
        public List<PlayerRankModel> RankList = new List<PlayerRankModel>();
        public int Page { get; set; }
        public int TotalCount { get; set; }
        public RankType Type { get; set; }
        public CampType Camp { get; set; }
    }
}
