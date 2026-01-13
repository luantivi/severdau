using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CareerInfo
    {
        public int CareerId { get; set; }

        public Dictionary<int, ContentInfo> ContentList = new Dictionary<int, ContentInfo>();
    }

    public class ContentInfo
    {
        public int ContentId { get; set; }

        public List<HashField_StatData> StatDatas = new List<HashField_StatData>();
    }
}
