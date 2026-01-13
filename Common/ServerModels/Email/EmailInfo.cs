using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class EmailInfo
    {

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

        private int taskId = 0;

        public int TaskId
        {
            get { return taskId; }
            set { taskId = value; }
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

        private string sendTime = string.Empty;
     
        private bool isDelete = false;

        public bool IsDelete
        {
            get { return isDelete; }
            set { isDelete = value; }
        }

        private int validityDate = 0;

        public int ValidityDate
        {
            get { return validityDate; }
            set { validityDate = value; }
        }
    }
}
