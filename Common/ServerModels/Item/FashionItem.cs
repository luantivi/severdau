using DataProperty;
using EnumerateUtility;

namespace ServerModels
{
    public class FashionItem : BaseItem
    {
        public int ActivateState { get; set; }//激活状态

        private int durationDay = 0;
        public int DurationDay
        {
            get { return durationDay; }
            set { durationDay = value; }
        }

        public int SonType { get; private set; }

        public FashionItem() : base()
        { }

        public override bool BindData(int id)
        {
            Data data = GetData("", id);
            if (data != null)
            {
                this.CanSell = false;
                this.Data = data;

                //TODO 绑定差异数据
                return true;
            }
            else
            {
                return false;
            }
        }

        public override bool Init(int ownerUid, ulong uid, int id, int num)
        {
            base.Init(ownerUid, uid, id, num);

            this.Type = ItemType.Fashion;

            return BindData(id);
        }


    }
}
