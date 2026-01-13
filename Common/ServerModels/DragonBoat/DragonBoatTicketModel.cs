using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DragonBoatTicketModel
    {
        public int Id { get; private set; }
        public int TicketId { get; private set; }
        public int ConsumeCount { get; private set; }
        public int GiveCount { get; private set; }

        public DragonBoatTicketModel(Data data)
        {
            Id = data.ID;
            TicketId = data.GetInt("Ticket");
            ConsumeCount = data.GetInt("ConsumeCount");
            GiveCount = data.GetInt("GiveCount");
        }
    }
}
