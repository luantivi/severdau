using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class ComposeItemInfo
    {
        private int id;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        private int itemId;

        public int ItemId
        {
            get { return itemId; }
            set { itemId = value; }
        }

        private Dictionary<int, int> material = new Dictionary<int, int>();

        public Dictionary<int, int> Material
        {
            get { return material; }
            set { material = value; }
        }
    }
}
