using EnumerateUtility;
using MySql.Data.MySqlClient;
using ServerModels;
using ServerShared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryUpdateDefensiveQueue : AbstractDBQuery
    {
        int uid;
        int heroId;
        int defensiveQueueNum;
        int defensivePositionNum;

        public QueryUpdateDefensiveQueue(int uid, int heroId, int defensiveQueueNum,int defensivePositionNum)
        {
            this.uid = uid;
            this.heroId = heroId;
            this.defensiveQueueNum = defensiveQueueNum;
            this.defensivePositionNum = defensivePositionNum;
        }

        public override bool Execute()
        {
            cmd.CommandText = string.Format(@"UPDATE `hero` SET defensive_queue_num=@defensiveQueueNum ,defensive_position_num=@defensivePositionNum WHERE owner_uid=@uid and hero_id=@heroId;");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@heroId", heroId);
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@defensive_queue_num", defensiveQueueNum);
            cmd.Parameters.AddWithValue("@defensive_position_num", defensivePositionNum);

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
