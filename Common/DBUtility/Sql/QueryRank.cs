using MySql.Data.MySqlClient;
using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryInsertRankReward : AbstractDBQuery
    {
        int pcUid;
        int Id;

        public QueryInsertRankReward(int pc_uid, int Id)
        {
            this.pcUid = pc_uid;
            this.Id = Id;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"INSERT INTO `rank_reward` (uid,rewardId) VALUES (@pcUid,@Id);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@pcUid", pcUid);
            cmd.Parameters.AddWithValue("@Id", Id);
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
