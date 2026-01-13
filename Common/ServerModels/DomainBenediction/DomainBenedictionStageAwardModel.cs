/*************************************************
    文 件 : DomainBenedictionStageAwardModel.cs
    日 期 : 2022年4月6日 17:42:46
    作 者 : jinzi
    策 划 : 
    说 明 : 阶段奖励表结构
*************************************************/

using DataProperty;

namespace ServerModels.DomainBenediction
{
    public class DomainBenedictionStageAwardModel
    {
        public int iTbId; /*\ 表id /*/
        public int iIntegralNum; /*\ 积分值 /*/
        public string strAward; /*\ 奖励 /*/
        
        public DomainBenedictionStageAwardModel(Data oTbData)
        {
            iTbId = oTbData.ID;
            iIntegralNum = oTbData.GetInt("IntegralNum");
            strAward = oTbData.GetString("Award");
        }
    }
}