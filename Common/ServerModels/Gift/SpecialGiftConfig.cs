using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class SpecialGiftConfig
    {
        public int Id { get; private set; }
        public int GiftType { get; private set; }
        public int SubType { get; private set; }
        public int GiftMaxLevel { get; private set; }
        public int FreeGiftId { get; private set; }

        public SpecialGiftConfig(Data data)
        {
            Id = data.ID;
            GiftType = data.GetInt("GiftType");
            SubType = data.GetInt("SubType");
            GiftMaxLevel = data.GetInt("GiftMaxLevel");
            FreeGiftId = data.GetInt("FreeGiftId");
        }
    }
}
