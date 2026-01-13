using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class WareHouseModel
    {
        public int Id { get; private set; }
        public int StoreLimit { get; private set; }
        public int OnceGetLimit { get; private set; }
        public int PageCount { get; private set; }
        public int WarehouseFullEmail { get; private set; }

        public WareHouseModel(Data data)
        {
            Id = data.ID;
            StoreLimit = data.GetInt("StoreLimit");
            OnceGetLimit = data.GetInt("OnceGetLimit");
            PageCount = data.GetInt("PageCount");
            WarehouseFullEmail = data.GetInt("WarehouseFullEmail");
        }
    }
}
