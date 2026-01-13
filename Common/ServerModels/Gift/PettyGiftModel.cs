using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class PettyGiftModel
    {
        public int Id { get; private set; }
        public int MainType { get; private set; }
        public int Type { get; private set; }    
        public int Duration { get; private set; }
        public int IsFirst { get; private set; }
        public int NextGiftId { get; private set; }
        public int NextOneRmbGift { get; private set;}

        public PettyGiftModel(Data data)
        {
            Id = data.ID;
            MainType = data.GetInt("MainType");
            Type = data.GetInt("Type");
            Duration = data.GetInt("Duration");
            IsFirst = data.GetInt("IsFirst");
            NextGiftId = data.GetInt("NextGiftId");
            NextOneRmbGift = data.GetInt("NextOneRmbGift");
        }
    }
}
