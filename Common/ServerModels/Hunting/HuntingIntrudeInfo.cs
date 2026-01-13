using System;

namespace ServerModels
{
    public class HuntingIntrudeInfo
    {
        public ulong Id { get; set; }
        public int Uid { get; set; }
        public int IntrudeId { get; set; }
        public int BuffSuitId { get; set; }
        public int JobLimit { get; set; }
        public DateTime EndTime { get; set; }
    }
}
