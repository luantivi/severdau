using MySql.Data.MySqlClient;
using System;

namespace DBUtility
{
    public class QueryLoadSecretArea : AbstractDBQuery
    {
        private int uid;

        public int SecretAreaId { get; private set; }
        public int state { get; private set; }
        public float passTime { get; private set; }

        public QueryLoadSecretArea(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT secretAreaId, state, passTime FROM `secret_area` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    SecretAreaId = reader.GetInt32(0);
                    state = reader.GetInt32(1);
                    passTime = reader.GetFloat(2);
                    break;
                }
                m_result = 1;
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

    public class QueryUpdateSecretArea: AbstractDBQuery
    {
        int uid, secretAreaId, state;
        int passTime;

        public QueryUpdateSecretArea(int uid, int secretAreaId, int state, int passTime)
        {
            this.uid = uid;
            this.secretAreaId = secretAreaId;
            this.state = state;
            this.passTime = passTime;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"UPDATE `secret_area` SET `secretAreaId`=@secretAreaId, `state`=@state, `passTime`=@passTime WHERE `uid`=@uid;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@secretAreaId", secretAreaId);
            cmd.Parameters.AddWithValue("@state", state);
            cmd.Parameters.AddWithValue("@passTime", passTime);
            cmd.Parameters.AddWithValue("@uid", uid);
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
