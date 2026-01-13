using CommonUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class TalentManager
    {
        /// <summary>
        /// 总天赋点
        /// </summary>
        public int TotalNum { get; set; }
        /// <summary>
        /// 未使用天赋点
        /// </summary>
        public int FreeNum { get; set; }

        /// <summary>
        /// 力量
        /// </summary>
        public int StrengthNum { get; set; }
        /// <summary>
        /// 体质
        /// </summary>
        public int PhysicalNum { get; set; }
        /// <summary>
        /// 敏捷
        /// </summary>
        public int AgilityNum { get; set; }
        /// <summary>
        /// 爆发
        /// </summary>
        public int OutburstNum { get; set; }

        public TalentManager(int totalTalent, int strength, int physical, int agility, int outburst)
        {
            StrengthNum = strength;
            PhysicalNum = physical;
            AgilityNum = agility;
            OutburstNum = outburst;

            SetTalentNum(totalTalent);
        }

        public void SetTalentNum(int totalTalent)
        {
            TotalNum = totalTalent;
            FreeNum = TotalNum - StrengthNum - PhysicalNum - AgilityNum - OutburstNum;
        }

        public bool CheckCanClick()
        {
            if (FreeNum > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void Click(int strength, int physical, int agility, int outburst)
        {
            //Dictionary<NatureType, int> heroTalents = new Dictionary<NatureType, int>();
            if (strength > 0 && FreeNum >= strength)
            {
                StrengthNum += strength;
                FreeNum -= strength;
                //heroTalents.Add(NatureType.PRO_POW, strength);
            }
            if (physical > 0 && FreeNum >= physical)
            {
                PhysicalNum += physical;
                FreeNum -= physical;
                //heroTalents.Add(NatureType.PRO_CON, physical);
            }
            if (agility > 0 && FreeNum >= agility)
            {
                AgilityNum += agility;
                FreeNum -= agility;
                //heroTalents.Add(NatureType.PRO_AGI, agility);
            }
            if (outburst > 0 && FreeNum >= outburst)
            {
                OutburstNum += outburst;
                FreeNum -= outburst;
                //heroTalents.Add(NatureType.PRO_EXP, outburst);
            }
            //return heroTalents;
        }

        public void Reset()
        {
            FreeNum = TotalNum;
            StrengthNum = 0;
            PhysicalNum = 0;
            AgilityNum = 0;
            OutburstNum = 0;
        }

        public void Inherit(TalentManager talent)
        {
            TotalNum = talent.TotalNum;
            FreeNum = talent.FreeNum;
            StrengthNum = talent.StrengthNum;
            PhysicalNum = talent.PhysicalNum;
            AgilityNum = talent.AgilityNum;
            OutburstNum = talent.OutburstNum;
        }
    }
}
