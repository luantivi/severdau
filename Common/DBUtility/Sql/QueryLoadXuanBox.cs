using System;
using ServerModels;

namespace DBUtility
{
    public class QueryLoadXuanBox : AbstractDBQuery
    {
        int uid;

        public XuanBoxInfo Info { get; private set; }

        public QueryLoadXuanBox(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 1;
            cmd.CommandText = @"SELECT lucky,luckySum,rewardList FROM xuan_box WHERE uid = @uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Info = new XuanBoxInfo
                    {
                        Lucky = reader.GetInt32(0),
                        LuckySum = reader.GetInt32(1),
                        RewardList = reader.GetString(2).ToList('|'),
                    };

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
            }
            return true;
        }
    }

    public class QueryUpdateXuanBox : AbstractDBQuery
    {
        private int uid;
        private XuanBoxInfo info;

        public QueryUpdateXuanBox(int uid, XuanBoxInfo info)
        {
            this.uid = uid;
            this.info = info;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `xuan_box` SET lucky=@lucky,luckySum=@luckySum,rewardList=@rewardList WHERE uid=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@lucky", info.Lucky);
            cmd.Parameters.AddWithValue("@luckySum", info.LuckySum);
            cmd.Parameters.AddWithValue("@rewardList", info.RewardList.ToString("|"));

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
            return true;
        }
    }

    public class QueryClearXuanBox : AbstractDBQuery
    {
        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `xuan_box` SET lucky=0,luckySum=0,`rewardList`='' WHERE `uid`>0;");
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
            return true;
        }
    }
}