using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ServerModels
{
    public class ServiceInfoModel
    {
        public string ConfigFile { get; set; }
        public string LocalSection { get; set; }
        public string Name { get; set; }
        public string DatabaseIp { get; set; }
        public string DatabasebPort { get; set; }

        public string CServerIp { get; set; }
        public string CServerPort { get; set; }
    }
}
