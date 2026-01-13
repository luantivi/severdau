using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class TaskLimit
    {
        public int Id { get; set; }
        public int Level { get; set; }
        public int ArenaLevel { get; set; }

        public List<int> UnlockHeros
        {
            get
            {
                return unlockHeros;
            }

            set
            {
                unlockHeros = value;
            }
        }

        private List<int> unlockHeros = new List<int>();

    }
}
