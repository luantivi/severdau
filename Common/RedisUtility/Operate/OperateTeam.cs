using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RedisUtility
{
    /// <summary>
    ///组队玩家基础信息
    /// </summary>
    public class TeamMemeberInfo
    {
        public int Uid = 0;
        public string Name = string.Empty;
        public int Sex = 0;
        public int Icon = 0;
        public bool ShowDIYIcon = false;
        public int IconFrame = 0;
        public int Level = 0;
        public int Job = 0;
        public int CampId = 0;
        public int HeroId = 0;
        public int GodType = 0;

        public static RedisValue[] playerBaseInfoHashFields = new RedisValue[]
         {
            HashField_Character.UID,
            HashField_Character.NAME,
            HashField_Character.SEX,

            HashField_Character.ICON,
            HashField_Character.SHOWDIYICON,
            HashField_Character.ICONFRAME,

            HashField_Character.LEVEL,
            HashField_Character.JOB,
            HashField_Character.CAMPID,
            HashField_Character.HEROID,
            HashField_Character.GODTYPE,
         };

        public TeamMemeberInfo()
        {
        }

        public TeamMemeberInfo(RedisValue[] info)
        {
            this.Uid = (int)info[0];
            this.Name = info[1];
            this.Sex = (int)info[2];
            this.Icon = (int)info[3];
            this.ShowDIYIcon = (bool)info[4];
            this.IconFrame = (int)info[5];
            this.Level = (int)info[6];
            this.Job = (int)info[7];
            this.CampId = (int)info[8];
            this.HeroId = (int)info[9];
            this.GodType = (int)info[9];
        }
    }

    public class OperateGetTeamMemberInfo : AbstractRedisOperate
    {
        int pcUid;
        public TeamMemeberInfo memberInfo;

        public OperateGetTeamMemberInfo(int pcUid)
        {
            this.pcUid = pcUid;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string key = MakeKey(HashKeyConst.PlayerInfo, pcUid.ToString());


                RedisValue[] values = redis.HashGet(key, TeamMemeberInfo.playerBaseInfoHashFields);
                if (values[0].IsNullOrEmpty)
                {
                    //如果有坏数据返回查找错误(注：这里不是一个严格的判断，只是以第一个数据为依据判断的）
                    m_result = -1;
                    return false;
                }
                else
                {
                    memberInfo = new TeamMemeberInfo(values);
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            m_result = 1;
            return true;
        }
    }

    public class OperateGetTeamMembersInfo : AbstractRedisOperate
    {
        List<int> uids;
        public Dictionary<int, TeamMemeberInfo> memberInfo;

        public OperateGetTeamMembersInfo(List<int> uids)
        {
            this.uids = uids;
        }

        public override bool Execute()
        {
            try
            {
                var redis = Conn.GetDatabase(RedisConfigOptions.DbNum);
                var batch = redis.CreateBatch();

                List<Task<RedisValue[]>> tasks = new List<Task<RedisValue[]>>();
                if (uids != null && uids.Count > 0)
                {
                    foreach (var item in uids)
                    {
                        string key = MakeKey(HashKeyConst.PlayerInfo, item);
                        Task<RedisValue[]> task = batch.HashGetAsync(key, TeamMemeberInfo.playerBaseInfoHashFields);
                        tasks.Add(task);
                    }

                    batch.Execute();
                    var taskAll = Task.WhenAll(tasks);
                    taskAll.Wait();
                    RedisValue[][] infos = taskAll.Result;

                    TeamMemeberInfo memInfo;
                    memberInfo = new Dictionary<int, TeamMemeberInfo>();

                    for (int i = 0; i < infos.Length; ++i)
                    {
                        if (infos[i][0].IsNullOrEmpty)
                        {
                            //如果有坏数据则不添加(注：这里不是一个严格的判断，只是以第一个数据为依据判断的，这里第一个数据选择为uid)
                            //破损数据也需要，否则无法发奖
                            continue;
                        }

                        memInfo = new TeamMemeberInfo(infos[i]);
                        memberInfo[memInfo.Uid] = memInfo;
                    }
                }
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            m_result = 1;
            return true;
        }
    }

}
