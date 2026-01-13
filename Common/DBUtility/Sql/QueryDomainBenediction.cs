using System;
using System.Collections.Generic;
using System.Linq;
using CommonUtility;
using ServerModels;
using ServerModels.DomainBenediction;
using ServerShared;

namespace DBUtility.Sql
{
    /// <summary>
    /// 查询数据库
    /// </summary>
    public class QueryLoadDomainBenedictionInfo : AbstractDBQuery
    {
        private int uid;
        public DbDomainBenedictionInfo oDbDomainInfo;

        public QueryLoadDomainBenedictionInfo(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText =
                @"SELECT `currSuccNum`, `currFreeNum`, `currHalfNum`, `currIntegralNum`, `getAwardId`, `strBaseAward`, `curDrawType` FROM `domain_benediction` WHERE uid = @uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    oDbDomainInfo = new DbDomainBenedictionInfo();
                    oDbDomainInfo.ICurrSuccNum = reader.GetInt32(0);
                    oDbDomainInfo.ICurrFreeNum = reader.GetInt32(1);
                    oDbDomainInfo.ICurrHalfNum = reader.GetInt32(2);
                    oDbDomainInfo.ICurrIntegralNum = reader.GetInt32(3);
                    oDbDomainInfo.LstGetAwardId = reader.GetString(4).ToList('|');
                    oDbDomainInfo.StrBaseAward = reader.GetString(5);
                    oDbDomainInfo.CurDrawType = reader.GetInt32(6);
                    
                    m_result = 1;
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
                //conn.Close();
            }

            return true;
        }
    }

    /// <summary>
    /// 神域赐福 数据库存储插入相关
    /// </summary>
    public class QueryInsertDomainBenedictionInfo : AbstractDBQuery
    {
        private int uid;
        private int iCurrSuccNum;
        private int iCurrFreeNum;
        private int iCurrHalfNum;
        private int iCurrIntegralNum;
        private string strGetAwardId;

        public QueryInsertDomainBenedictionInfo(int uid, int iCurrSuccNum, int iCurrFreeNum, int iCurrHalfNum,
            int iCurrIntegralNum, string strGetAwardId)
        {
            this.uid = uid;
            this.iCurrSuccNum = iCurrSuccNum;
            this.iCurrFreeNum = iCurrFreeNum;
            this.iCurrHalfNum = iCurrHalfNum;
            this.iCurrIntegralNum = iCurrIntegralNum;
            this.strGetAwardId = strGetAwardId;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(
                @"INSERT INTO `domain_benediction` (`uid`, `currSuccNum`, `currFreeNum`, `currHalfNum`, `currIntegralNum`, `getAwardId`) VALUES (@uid, @currSuccNum, @currFreeNum, @currHalfNum, @currIntegralNum, @getAwardId);");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@currSuccNum", iCurrSuccNum);
            cmd.Parameters.AddWithValue("@currFreeNum", iCurrFreeNum);
            cmd.Parameters.AddWithValue("@currHalfNum", iCurrHalfNum);
            cmd.Parameters.AddWithValue("@currIntegralNum", iCurrIntegralNum);
            cmd.Parameters.AddWithValue("@getAwardId", strGetAwardId);

            try
            {
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                //conn.Close();
            }

            return true;
        }
    }

    /// <summary>
    /// 神域赐福 数据库数据更新
    /// </summary>
    public class QueryUpdateDomainBenedictionInfo : AbstractDBQuery
    {
        private int uid;
        private int iCurrSuccNum;
        private int iCurrFreeNum;
        private int iCurrHalfNum;
        private int iCurrIntegralNum;
        private string strGetAwardId;
        private string strBaseAward;
        private int curDrawType;

        public QueryUpdateDomainBenedictionInfo(int uid, int iCurrSuccNum, int iCurrFreeNum, int iCurrHalfNum, int iCurrIntegralNum, string strGetAwardId, string strBaseAward, int curDrawType)
        {
            this.uid = uid;
            this.iCurrSuccNum = iCurrSuccNum;
            this.iCurrFreeNum = iCurrFreeNum;
            this.iCurrHalfNum = iCurrHalfNum;
            this.iCurrIntegralNum = iCurrIntegralNum;
            this.strGetAwardId = strGetAwardId;
            this.strBaseAward = strBaseAward;
            this.curDrawType = curDrawType;
        }

        public override bool Execute()
        {
            cmd.CommandText =
                string.Format(
                    @"UPDATE `domain_benediction` SET `currSuccNum`=@currSuccNum, `currFreeNum`=@currFreeNum, `currHalfNum`=@currHalfNum, `currIntegralNum`=@currIntegralNum, `getAwardId`=@getAwardId, `strBaseAward`=@strBaseAward, `curDrawType`=@curDrawType WHERE `uid`=@uid;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@currSuccNum", iCurrSuccNum);
            cmd.Parameters.AddWithValue("@currFreeNum", iCurrFreeNum);
            cmd.Parameters.AddWithValue("@currHalfNum", iCurrHalfNum);
            cmd.Parameters.AddWithValue("@currIntegralNum", iCurrIntegralNum);
            cmd.Parameters.AddWithValue("@getAwardId", strGetAwardId);
            cmd.Parameters.AddWithValue("@strBaseAward", strBaseAward);
            cmd.Parameters.AddWithValue("@curDrawType", curDrawType);

            try
            {
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                //conn.Close();
            }

            return true;
        }
    }
    
    public class QueryClearDomainBenedictionInfo : AbstractDBQuery
    {
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `domain_benediction` SET `currSuccNum`=0, `currFreeNum`=0, `currHalfNum`=0, `currIntegralNum`=0, `getAwardId`='', `strBaseAward`='', `curDrawType`=0;");
            cmd.CommandType = System.Data.CommandType.Text;
            try
            {
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = null;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                //conn.Close();
            }
            return true;
        }
    }
}