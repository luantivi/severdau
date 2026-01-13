using System;

namespace ServerModels
{
    public class ActionInfo
    {
        public int Id { get; set; }
        public int Num { get; set; }
        public int State { get; set; }
        public int Time { get; set; }
        public string Infos { get; set; }

        public ActionInfo()
        {
            Infos = string.Empty;
        }
    }
}
