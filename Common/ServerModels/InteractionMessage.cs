using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class InteractionMessage
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public string ParamString { get; set; }
        public int ParamInt { get; set; }
        public float ParamFloat { get; set; }
        public DateTime SendTime { get; set; }
        public int ZoneNpcId { get; set; }
    }
}
