using ServerModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DBUtility
{
    public class QueryLoadHeroGod : AbstractDBQuery
    {
        private int uid;
        private List<HeroGodInfo> heroGodList = new List<HeroGodInfo>();

        public List<HeroGodInfo> HeroGodList => heroGodList;

        public QueryLoadHeroGod(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT heroId, godType, equipGodType FROM `hero_god` WHERE uid = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    HeroGodInfo info = new HeroGodInfo()
                    {
                        HeroId = reader.GetInt32(0),
                        EquipGodType = reader.GetInt32(2),
                    };

                    string godInfo = reader.GetString(1);
                    info.GodType = godInfo.Split('|').ToList().ConvertAll(x => int.Parse(x));

                    heroGodList.Add(info);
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
            }
            return true;
        }

    }

    public class QueryLoadIdHeroGod : AbstractDBQuery
    {
        private int uid, heroId;
        public int EquipedGodType { get; private set; }

        public QueryLoadIdHeroGod(int uid, int heroId)
        {
            this.uid = uid;
            this.heroId = heroId;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT heroId, equipGodType FROM `hero_god` WHERE uid = @uid and heroId=@heroId ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", heroId);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    EquipedGodType = reader.GetInt32(0);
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
            }
            return true;
        }

    }

    public class QueryInsertHeroGod : AbstractDBQuery
    {
        private int uid;
        private HeroGodInfo heroGodInfo;

        public QueryInsertHeroGod(int uid, HeroGodInfo info)
        {
            this.uid = uid;
            heroGodInfo = info;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"Insert into `hero_god`(`uid`, `heroId`, `godType`, `equipGodType`) VALUES (@uid, @heroId, @godType,@equipGodType);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", heroGodInfo.HeroId);
            cmd.Parameters.AddWithValue("@godType", string.Join("|", heroGodInfo.GodType));
            cmd.Parameters.AddWithValue("@equipGodType", heroGodInfo.EquipGodType);

            try
            {
                m_result = cmd.ExecuteNonQuery();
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

    public class QueryUpdateHeroGod : AbstractDBQuery
    {
        private int uid;
        private HeroGodInfo heroGodInfo;

        public QueryUpdateHeroGod(int uid, HeroGodInfo info)
        {
            this.uid = uid;
            heroGodInfo = info;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"update `hero_god` set `godType`=@godType, `equipGodType`=@equipGodType WHERE uid=@uid and heroId=@heroId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", heroGodInfo.HeroId);
            cmd.Parameters.AddWithValue("@godType", string.Join("|", heroGodInfo.GodType));
            cmd.Parameters.AddWithValue("@equipGodType", heroGodInfo.EquipGodType);

            try
            {
                m_result = cmd.ExecuteNonQuery();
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
}
