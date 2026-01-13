using CommonUtility.Job;
using DBUtility;
using MySql.Data.MySqlClient;
using ServerModels;
using ServerShared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{

    [DataContract]
    public class RoleInfo
    {
        [DataMember(Order = 0, IsRequired = true)]
        public string roleName;
        [DataMember(Order = 1, IsRequired = true)]
        public int roleLevel;
        [DataMember(Order = 2, IsRequired = true)]
        public string account;
        [DataMember(Order = 3, IsRequired = true)]
        public int roleId;
        [DataMember(Order = 4, IsRequired = true)]
        public string lastLoginTime;
        [DataMember(Order = 5, IsRequired = true)]
        public int vipLevel;
        [DataMember(Order = 6, IsRequired = true)]
        public int rechargeSum;
        [DataMember(Order = 7, IsRequired = true)]
        public string partnerId;
        [DataMember(Order = 8, IsRequired = true)]
        public string registerTime;
    }

    public class QueryRoleInfo : AbstractDBQuery
    {
        int uid;
        public RoleInfo roleInfo;

        public QueryRoleInfo(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            cmd.CommandText = @"SELECT `charName`,`level`,`accountName`,`uid`,`lastLoginTime`,`channelName` ,`createdTime`
                                FROM `character` WHERE uid = @uid; 
                                SELECT `accumulate_price` FROM `recharge` WHERE pc_uid = @uid";
            cmd.Parameters.AddWithValue("@uid", uid);
            try
            {
                m_result = -1;
                reader = cmd.ExecuteReader();

                roleInfo = new RoleInfo();
                roleInfo.vipLevel = 1;

                if (reader.Read())
                {
                    roleInfo.roleName = reader.GetString(0);
                    roleInfo.roleLevel = reader.GetInt32(1);
                    roleInfo.account = reader.GetString(2);
                    roleInfo.roleId = reader.GetInt32(3);
                    roleInfo.lastLoginTime = reader.GetDateTime(4).ToString();
                    roleInfo.partnerId = reader.GetString(5);
                    roleInfo.registerTime = reader.GetDateTime(6).ToString();
                }
                if (reader.NextResult())
                {
                    if (reader.Read())
                    {
                        roleInfo.rechargeSum = reader.GetInt32(0);
                    } 
                }
                m_result = 1;
            }
            catch (Exception e)
            {
                m_result = null;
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

}
