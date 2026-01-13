using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class ShrekInvitationInfo
    {
        public int Id { get; set; }
        public RewardGetState GetState { get; set; }
        public int GetTime { get; set; }
    }
}
