using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class RechargePriceModel
    {
        public int Id { get; private set; }
        public float Price { get; private set; }
        public float Money { get; private set; }//cent
        public int Diamond { get; private set; }
       
        public RechargePriceModel(Data data)
        {
            Id = data.ID;
            Price = data.GetFloat("Price");
            Money = data.GetFloat("Money");
            Diamond = data.GetInt("Diamond");
        }
    }
}
