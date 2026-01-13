using DataProperty;
using EnumerateUtility;

namespace ServerModels
{
    public abstract class BaseItem
    {
        public ulong Uid { get; set; }//道具唯一id，主要用于区分一种道具有多个的情况

        public ItemType Type { get; set; }//道具类型

        public int Id { get; set; }//道具id

        public int OwnerUid { get; set; }//道具所属pcid

        public int PileNum { get; set; }//数量

        public EquipIndexType EquipIndexType { get; set; }//装备类型

        public int Announce { get; set; }//播报

        public int GenerateTime { get; set; }

        public string PastDateTime { get; set; }

        public bool CanSell { get; set; }//是否可以出售

        public Data Data { get; protected set; }

        public abstract bool BindData(int id);

        public BaseItem()
        {
            this.GenerateTime = 0;
            this.PastDateTime = "";
        }

        public virtual bool Init(int ownerUid, ulong uid, int id, int num)
        {
            this.OwnerUid = ownerUid;
            this.Uid = uid;
            this.Id = id;
            this.PileNum = num;

            return true;
        }

        public static Data GetData(string dataName, int id)
        {
            return DataListManager.inst.GetData(dataName, id);
        }
    }
}
