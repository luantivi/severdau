using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CreateCharacterModel
    {
        public int Uid { get; set; }
        public int Level = 1;
        public string AccountName { get; set; }
        public string ChannelName { get; set; }
        public string CharName { get; set; }

        public string SDKUuid { get; set; }

        public int HeroId { get; set; }
        public int HeroLevel = 1;
        public int HeroTitileLevel = 0;
        public int HeroAwakenLevel = -1;
        public int GodType { get; set; }
        public int Sex { get; set; }
        public int Job { get; set; }
        public int MainId { get; set; }
        public int SourceMain { get; set; }
        public int Channel = 1;
        public int MapId { get; set; }
        public float PosX { get; set; }
        public float PosY { get; set; }
        public int FashionId { get; set; }
        public int FaceIconId { get; set; }
        public int BagSpace { get; set; }

        public Dictionary<string, int> CountList = new Dictionary<string, int>();
        public int PowerLimit { get; set; }
        public int AcrossOceanDiff { get; set; }

        //public string SystemFashionId { get; set; }
        public List<HeroCreateModel> Heros = new List<HeroCreateModel>();


        public List<ItemCreateModel> Items = new List<ItemCreateModel>();

        public string FirstMainQueueName { get; set; }
    }

    public class ItemCreateModel
    {
        public ulong uid;
        public int equipIndex = 0;
        public int typeId = 0;
        public int num = 1;
        public int time = 0;
    }
    public class HeroCreateModel
    {
        public int id;
        public int equipIndex = 0;
        public int state = 0;
        public int level = 1;
        public int titleLevel = 0;
        public int strength = 0;
        public int physical = 0;
        public int agility = 0;
        public int outburst = 0;
        public int awakenLevel = -1;
    }
}
