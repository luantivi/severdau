using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class ResonanceGridInfo
    {
        public int Index { get; set; }
        //public HeroInfo HeroInfoBak { get; set; }
        public DateTime GridCdTime { get; set; }
        public ResonanceHeroInfo RollbackInfo { get; set; }

        public ResonanceGridInfo(int index)
        {
            Index = index;
            //HeroInfoBak = new HeroInfo();
            GridCdTime = CommonUtility.Timestamp.UnixStartTime;
            RollbackInfo = new ResonanceHeroInfo();
        }

        public void Rollback(DateTime nowTime)
        {
            RollbackInfo = new ResonanceHeroInfo();
            GridCdTime = nowTime;
        }

        public void AddNew(HeroInfo info)
        {
            RollbackInfo = new ResonanceHeroInfo();
            RollbackInfo.Id = info.Id;
            RollbackInfo.Level = info.Level;
            RollbackInfo.Exp = info.Exp;
            RollbackInfo.AwakenLevel = info.AwakenLevel;
        }
    }

    public class ResonanceHeroInfo
    {
        public int Id { get; set; }
        /// <summary>
        /// 等级
        /// </summary>
        public int Level { get; set; }
        /// <summary>
        /// 经验
        /// </summary>
        public int Exp { get; set; }
        /// <summary>
        /// 觉醒等级
        /// </summary>
        public int AwakenLevel { get; set; }

        ///// <summary>
        ///// 等级
        ///// </summary>
        //public int TitleLevel { get; set; }
        ///// <summary>
        ///// 力量
        ///// </summary>
        //public int StrengthNum { get; set; }
        ///// <summary>
        ///// 体质
        ///// </summary>
        //public int PhysicalNum { get; set; }
        ///// <summary>
        ///// 敏捷
        ///// </summary>
        //public int AgilityNum { get; set; }
        ///// <summary>
        ///// 爆发
        ///// </summary>
        //public int OutburstNum { get; set; }
    }
}
