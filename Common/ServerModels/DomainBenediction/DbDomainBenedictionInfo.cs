/*************************************************
    文 件 : DbDomainBenedictionInfo.cs
    日 期 : 2022年4月7日 9:15:47
    作 者 : jinzi
    策 划 : 
    说 明 : 数据库转换类
*************************************************/

using System.Collections.Generic;

namespace ServerModels.DomainBenediction
{
    public class DbDomainBenedictionInfo
    {
        #region [member variable]

        private int iUid;
        private int iCurrSuccNum;
        private int iCurrFreeNum;
        private int iCurrHalfNum;
        private int iCurrIntegralNum;
        private List<int> lstGetAwardId;
        private string strBaseAward;
        private int curDrawType;
        
        #endregion

        #region [get set]

        public int IUid
        {
            get => iUid;
            set => iUid = value;
        }

        public int ICurrSuccNum
        {
            get => iCurrSuccNum;
            set => iCurrSuccNum = value;
        }

        public int ICurrFreeNum
        {
            get => iCurrFreeNum;
            set => iCurrFreeNum = value;
        }

        public int ICurrHalfNum
        {
            get => iCurrHalfNum;
            set => iCurrHalfNum = value;
        }

        public int ICurrIntegralNum
        {
            get => iCurrIntegralNum;
            set => iCurrIntegralNum = value;
        }

        public List<int> LstGetAwardId
        {
            get => lstGetAwardId;
            set => lstGetAwardId = value;
        }

        public string StrBaseAward
        {
            get => strBaseAward;
            set => strBaseAward = value;
        }

        public int CurDrawType
        {
            get => curDrawType;
            set => curDrawType = value;
        }
        #endregion
    }
}