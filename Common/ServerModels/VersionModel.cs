using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    class VersionModel
    {
        private int id = 0;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        private string name = string.Empty;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        private string http = string.Empty;

        public string Http
        {
            get { return http; }
            set { http = value; }
        }

        private string message = string.Empty;

        public string Message
        {
            get { return message; }
            set { message = value; }
        }

        private int type = 0;

        public int Type
        {
            get { return type; }
            set { type = value; }
        }
    }
}
