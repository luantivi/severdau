using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class TaskRelationModel
    {
        public int TaskId { get; set; }
        public int MainId { get; set; }
        public int OpenLevel { get; set; }
        private List<int> subIds = new List<int>();

        public List<int> SubIds
        {
            get { return subIds; }
            set { subIds = value; }
        }
    }
}
