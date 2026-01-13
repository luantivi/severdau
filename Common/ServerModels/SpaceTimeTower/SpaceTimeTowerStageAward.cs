/*************************************************
    文 件 : SpaceTimeTowerStageAward.cs
    日 期 : 2022年3月16日 17:01:12
    作 者 : jinzi
    策 划 : 
    说 明 : 阶段奖励
*************************************************/

using DataProperty;

namespace ServerModels
{
    public class SpaceTimeTowerStageAward
    {
        public int iId; /*\ 表id /*/
        public int iStage; /*\ 当前难度 /*/
        public int iPage; /*\ 页签 一个页签领取一次奖励 /*/
        public int iTier; /*\ 层数 /*/
        public string strAward; /*\ 奖励信息 /*/

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="oData"></param>
        public SpaceTimeTowerStageAward(Data oData)
        {
            iId = oData.ID;
            iStage = oData.GetInt("stage");
            iPage = oData.GetInt("page");
            iTier = oData.GetInt("tier");
            strAward = oData.GetString("award");
        }
    }
}