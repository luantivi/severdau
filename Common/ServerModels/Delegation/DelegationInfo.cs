using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DelegationInfo
    {
        private List<DBDelegationItem> itemList = new List<DBDelegationItem>();
        public List<DBDelegationItem> ItemList => itemList;

        public void AddItem(DBDelegationItem item)
        {
            itemList.Add(item);
        }
    }

    public class DBDelegationItem
    {
        public int DelegationId { get; set; }
        public int NameId { get; set; }
        public int State { get; set; }
        public List<int> HeroIds { get; set; }
        public DateTime EndTime { get; set; }
    }
}
