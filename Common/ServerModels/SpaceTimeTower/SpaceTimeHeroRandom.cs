/*************************************************
    文 件 : SpaceTimeHeroRandom.cs
    日 期 : 2022年3月10日 17:02:53
    作 者 : jinzi
    策 划 :   
    说 明 : 表SpaceTimeHeroRandom对应类
*************************************************/

using DataProperty;

namespace ServerModels
{
    public class SpaceTimeHeroRandom
    {
        public int iId; /*\ 表id /*/
        public int iGroupId; /*\ 组id /*/
        public int iHeroId; /*\ 英雄id /*/
        public int iWeek;  /*\ 活动周数 /*/

        public SpaceTimeHeroRandom(Data oXmlData)
        {
            iId = oXmlData.GetInt("id");
            iGroupId = oXmlData.GetInt("GroupId");
            iHeroId = oXmlData.GetInt("HeroId");
            iWeek = oXmlData.GetInt("Week");
        }
    }
}