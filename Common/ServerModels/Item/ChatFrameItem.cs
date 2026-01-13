using DataProperty;
using EnumerateUtility;

namespace ServerModels
{
    public class ChatFrameItem : BaseItem
    {
        public int ActivateState { get; set; }//激活状态

        public ChatFrameItem() : base()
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

            this.Type = ItemType.ChatFrame;

            return BindData(id);
        }
    }
}
