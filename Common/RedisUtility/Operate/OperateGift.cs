using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisUtility
{
    public class OperateAddGiftRecord : AbstractRedisOperate
    {
        int pcUid;
        int charatorId;
        int itemId;
        int itemNum;
        ulong time;
        bool isFull = false;

        public OperateAddGiftRecord(int pcUid,int charatorId,int itemId,int itemNum,ulong time,bool isFull =false)
        {
            this.pcUid = pcUid;
            this.charatorId = charatorId;
            this.itemId = itemId;
            this.itemNum = itemNum;
            this.isFull = isFull;
            this.time = time;
        }
        public override bool Execute()
        {
            try
            {
                var db = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string charkey = MakeKey(HashKeyConst.PlayerInfo, pcUid.ToString());
                string name = db.HashGet(charkey, HashField_Character.NAME);
                if (!string.IsNullOrEmpty(name))
                {
                    string value = string.Format("{0}:{1}:{2}:{3}", name, itemId, itemNum, time);
                    string giftRecordKey = MakeKey(ListKeyConst.GiftRecord, charatorId);
                    db.ListLeftPush(giftRecordKey, value, When.Always, CommandFlags.FireAndForget);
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

    public class OperateGetGiftRecord : AbstractRedisOperate
    {
        int pcUid;
        int count=1;
        int page=1;

        public RedisValue[] GiftRecords;

        public OperateGetGiftRecord(int pcUid,int page =0,int count = 1)
        {
            this.pcUid = pcUid;
            this.page = page; 
            this.count = count;
        }
        public override bool Execute()
        {
            try
            {
                var db = Conn.GetDatabase(RedisConfigOptions.DbNum);
                string giftRecordKey = MakeKey(ListKeyConst.GiftRecord, pcUid);
                if (count >0)
                {
                    long start = page * count;
                    long stop = (page+1) * count-1;
                    GiftRecords = db.ListRange(giftRecordKey, start, stop);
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
