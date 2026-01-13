using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class CharacterEnterInfo
    {
        public int Uid { get; set; }
        public int MainId { get; set; }
        public int MapId { get; set; }
        public int Channel { get; set; }


        public string Name { get; set; }
        public int Level { get; set; }
        public int Job { get; set; }
        public int Sex { get; set; }
        public int Camp { get; set; }
        public int HeroId { get; set; }
        public int HeroLevel { get; set; }
        public int HeroTitleLevel { get; set; }
        public int HeroAwrakenLevel { get; set; }
        public int FashionId { get; set; }
        public int FaceIcon { get; set; }
        public bool ShowFaceJpg { get; set; }
        public int FollowerId { get; set; }
    }
}
