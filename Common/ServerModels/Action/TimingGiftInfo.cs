using System;

namespace ServerModels
{
    public class TimingGiftInfo
    {
        public ulong Id { get; set; }
        public int ProductId { get; set; }
        public int ActionId { get; set; }
        public int TimingGiftType { get; set; }
        public bool Buyed { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime BuyedTime { get; set; }

        public TimingGiftInfo()
        {
            CreateTime = DateTime.Now;
        }
    }
}
