using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBUtility
{
    public class QueryLoadThemePass : AbstractDBQuery
    {
        private int uid;
        public Dictionary<int, DbThemePassItem> List = new Dictionary<int, DbThemePassItem>();

        public QueryLoadThemePass(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = "SELECT themeType, passLevel, exp, basicRewardedLevels, superRewardedLevels, bought FROM theme_pass WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    DbThemePassItem item = new DbThemePassItem();
                    item.ThemeType = reader.GetInt32(0);
                    item.PassLevel = reader.GetInt32(1);
                    item.Exp = reader.GetInt32(2);
                    item.BasicRewardedLevels = reader.GetString(3);
                    item.SuperRewardedLevels = reader.GetString(4);
                    item.Bought = reader.GetInt32(5);
                    List.Add(item.ThemeType, item);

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

    public class QueryUpdateThemePassRewardedLevels : AbstractDBQuery
    {
        private int uid;
        private int themeType;
        private string basicRewardedLevels;
        private string superRewardedLevels;
        public QueryUpdateThemePassRewardedLevels(int uid, int themeType, string basicRewardedLevels, string superRewardedLevels)
        {
            this.uid = uid;
            this.themeType = themeType;
            this.basicRewardedLevels = basicRewardedLevels;        
            this.superRewardedLevels = superRewardedLevels;
        }
        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `theme_pass` SET `basicRewardedLevels`=@basicRewardedLevels,`superRewardedLevels`=@superRewardedLevels WHERE uid=@uid AND themeType = @themeType;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@themeType", themeType);
            cmd.Parameters.AddWithValue("@basicRewardedLevels", basicRewardedLevels);
            cmd.Parameters.AddWithValue("@superRewardedLevels", superRewardedLevels);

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

    public class QueryInsertThemePassInfo : AbstractDBQuery
    {     
        private int uid;
        private int themeType;       

        public QueryInsertThemePassInfo(int uid, int themeType)
        {
            this.uid = uid;
            this.themeType = themeType;           
        }

        public override bool Execute()
        {          
            cmd.CommandText = "INSERT INTO `theme_pass` (uid, themeType) VALUES (@uid,@themeType);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@themeType", themeType);         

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

    public class QueryUpdateThemePassBuyState : AbstractDBQuery
    {
        private int uid;
        private int themeType;
        private int bought;
        public QueryUpdateThemePassBuyState(int uid, int themeType, int bought)
        {
            this.uid = uid;
            this.themeType = themeType;
            this.bought = bought;
        }
        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `theme_pass` SET `bought`=@bought WHERE uid=@uid AND themeType = @themeType;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@themeType", themeType);
            cmd.Parameters.AddWithValue("@bought", bought);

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

    public class QueryUpdateThemePassLevelExp : AbstractDBQuery
    {
        private int uid;
        private int themeType;
        private int passLevel;
        private int exp;
        public QueryUpdateThemePassLevelExp(int uid, int themeType, int passLevel, int exp)
        {
            this.uid = uid;
            this.themeType = themeType;
            this.passLevel = passLevel;
            this.exp = exp;
        }
        public override bool Execute()
        {
            cmd.CommandText = "UPDATE `theme_pass` SET `passLevel`=@passLevel, `exp`=@exp WHERE uid=@uid AND themeType = @themeType;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@themeType", themeType);
            cmd.Parameters.AddWithValue("@passLevel", passLevel);
            cmd.Parameters.AddWithValue("@exp", exp);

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
