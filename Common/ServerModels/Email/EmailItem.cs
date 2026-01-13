using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EnumerateUtility;

namespace ServerModels
{
    //class TimeModel
    //{
    //}
    public class EmailItem
    {
        private ulong uid = 0;

        public ulong Uid
        {
            get { return uid; }
            set { uid = value; }
        }

        private int id = 0;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        private int type = 0;

        public int Type
        {
            get { return type; }
            set { type = value; }
        }

        private EmailReadType isRead = EmailReadType.NotRead;
        public EmailReadType IsRead
        {
            get { return isRead; }
            set { isRead = value; }
        }

        private int isGet = 0;
        public int IsGet
        {
            get { return isGet; }
            set { isGet = value; }
        }

        private string fromName = string.Empty;

        public string FromName
        {
            get { return fromName; }
            set { fromName = value; }
        }

        private string title = string.Empty;

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        private string body = string.Empty;

        public string Body
        {
            get { return body; }
            set { body = value; }
        }

        private string rewards = string.Empty;

        public string Rewards
        {
            get { return rewards; }
            set { rewards = value; }
        }

        private string param = string.Empty;

        public string Param
        {
            get { return param; }
            set { param = value; }
        }

        private int deleteTime = 0;

        public int DeleteTime
        {
            get { return deleteTime; }
            set { deleteTime = value; }
        }

        private int sendTime = 0;

        public int SendTime
        {
            get { return sendTime; }
            set { sendTime = value; }
        }

        private EmailDbTable dataBase = 0;
        public EmailDbTable DataBase
        {
            get { return dataBase; }
            set { dataBase = value; }
        }

        //private List<AttachmentModel> attachments = new List<AttachmentModel>();

        //internal List<AttachmentModel> Attachments
        //{
        //    get { return attachments; }
        //    set { attachments = value; }
        //}
        //private const string DATETIME_DATE_STRING = "yyyy-MM-dd HH:mm";

        //public void InitSystem(Data data)
        //{
        //    type = (int)EmailType.System;
        //    Data = data;
        //    //Data data = DataListManager.inst.GetData("Email", id);
        //    Id = data.ID;
        //    Name = data.Name;
        //    IsAll = data.GetInt("IsAll");
        //    //FromName = data.GetString("FromName");
        //    //Title = data.GetString("Title");
        //    //Body = data.GetString("Text");
        //    Rewards = data.GetString("Reward");
        //    //if (string.IsNullOrEmpty(Rewards))
        //    //{
        //    //    NoReward = 1;
        //    //}
        //    //else
        //    //{
        //    //    NoReward = 0;
        //    //}
        //    DeleteTime = data.GetString("Delete");
        //    if (string.IsNullOrEmpty(DeleteTime))
        //    {
        //        DeleteTime = null;
        //    }
        //    else
        //    {
        //        DateTime deleteDateTime = DateTime.Parse(DeleteTime);
        //        DeleteTime = deleteDateTime.ToString(DATETIME_DATE_STRING);
        //    }

        //    SendTime = data.GetString("Send");
        //    if (string.IsNullOrEmpty(DeleteTime))
        //    {
        //        SendTime = null;
        //    }
        //    else
        //    {
        //        DateTime sendDateTime = DateTime.Parse(data.GetString("Send"));
        //        SendTime = sendDateTime.ToString(DATETIME_DATE_STRING);
        //    }

        //    string idsString = data.GetString("PlayerId");
        //    if (!string.IsNullOrEmpty(idsString))
        //    {
        //        string[] ids = idsString.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
        //        foreach (string pkayerId in ids)
        //        {
        //            if (string.IsNullOrEmpty(PlayerIds))
        //            {
        //                PlayerIds += string.Format("({0}", pkayerId);
        //            }
        //            else
        //            {
        //                PlayerIds += string.Format(", {0}", pkayerId);
        //            }
        //            //PlayerIds += string.Format("<uid>{0}</uid>", pkayerId);
        //            pcUids[int.Parse(pkayerId)] = 1;
        //        }
        //        if (!string.IsNullOrEmpty(PlayerIds))
        //        {
        //            PlayerIds += ")";
        //        }
        //    }
        //}

        //public void InitArena(Data data)
        //{
        //    type = (int)EmailType.Arena;
        //    Data = data;
        //    //Data data = DataListManager.inst.GetData("Email", id);
        //    Id = data.ID;
        //    Name = data.Name;
        //    //IsAll = data.GetInt("IsAll");
        //    //FromName = data.GetString("FromName");
        //    //Title = data.GetString("Title");
        //    //Body = data.GetString("Text");
        //    Rewards = data.GetString("Reward");
        //    //if (string.IsNullOrEmpty(Rewards))
        //    //{
        //    //    NoReward = 1;
        //    //}
        //    //else
        //    //{
        //    //    NoReward = 0;
        //    //}
        //    string ranks = data.GetString("Rank");
        //    //string[] rank = StringSplit.GetArray("|", ranks);
        //    //StartNum = int.Parse(rank[0]);
        //    //EndNum = int.Parse(rank[1]);
        //    DeleteTime = null;
        //}

        //public void InitArenaFirst(Data data)
        //{
        //    type = (int)EmailType.ArenaFirst;
        //    Data = data;
        //    Id = data.ID;
        //    Name = data.Name;
        //    Rewards = data.GetString("Reward");
        //    //if (string.IsNullOrEmpty(Rewards))
        //    //{
        //    //    NoReward = 1;
        //    //}
        //    //else
        //    //{
        //    //    NoReward = 0;
        //    //}
        //    //string ranks = data.GetString("Rank");
        //    //string[] rank = StringSplit.GetArray("|", ranks);
        //    //StartNum = int.Parse(rank[0]);
        //    //EndNum = int.Parse(rank[1]);
        //    DeleteTime = null;
        //}
    }
}
