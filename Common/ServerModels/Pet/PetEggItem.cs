using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class PetEggItem
    {
        public ulong Uid
        { get; private set; }

        public int Id
        { get; private set; }

        public int HatchStartTime
        { get; private set; }

        //private Data data = null;

        public PetEggItem(ulong uid, int id, int hatchStartTime = 0)
        {
            Uid = uid;
            Id = id;
            HatchStartTime = hatchStartTime;
            //BindData();
        }
     
        //private void BindData()
        //{
        //    if (Id > 0)
        //    {
        //        data = DataListManager.inst.GetData("PetEgg", Id);
        //    }
        //    else
        //    {
        //        Logger.Log.Warn($"have no this petEgg model id");
        //    }
        //}

        public void SetHatchStartTime(int time)
        {
            HatchStartTime = time;
        }
    }
}
