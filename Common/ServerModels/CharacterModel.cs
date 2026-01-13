using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    class CharacterModel
    {
        //string jobId = string.Empty;

        //public string JobId
        //{
        //    get { return jobId; }
        //    set { jobId = value; }
        //}

        string name = string.Empty;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        int zoneId = 0;

        public int ZoneId
        {
            get { return zoneId; }
            set { zoneId = value; }
        }

        float posX = 0;

        public float PosX
        {
            get { return posX; }
            set { posX = value; }
        }

        float posY = 0;

        public float PosY
        {
            get { return posY; }
            set { posY = value; }
        }
        //uint start_exp { get; set; }
        //int start_gold { get; set; }
        //int start_diamond { get; set; }
        //int start_heart { get; set; }
        //int start_stamina { get; set; }
        //int damage{get;set;}
        //int attackMax = 0;

        //public int AttackMax
        //{
        //    get { return attackMax; }
        //    set { attackMax = value; }
        //}
        //int attackMin = 0;

        //public int AttackMin
        //{
        //    get { return attackMin; }
        //    set { attackMin = value; }
        //}
        //int armor = 0;

        //public int Armor
        //{
        //    get { return armor; }
        //    set { armor = value; }
        //}
        //int hpMax = 0;

        //public int HpMax
        //{
        //    get { return hpMax; }
        //    set { hpMax = value; }
        //}
        //int hpGen = 0;

        //public int HpGen
        //{
        //    get { return hpGen; }
        //    set { hpGen = value; }
        //}
        //int epMax = 0;

        //public int EpMax
        //{
        //    get { return epMax; }
        //    set { epMax = value; }
        //}
        //int epGen = 0;

        //public int EpGen
        //{
        //    get { return epGen; }
        //    set { epGen = value; }
        //}
        //int hitRate = 0;

        //public int HitRate
        //{
        //    get { return hitRate; }
        //    set { hitRate = value; }
        //}
        //int dodge = 0;

        //public int Dodge
        //{
        //    get { return dodge; }
        //    set { dodge = value; }
        //}
        //int criticalRate = 0;

        //public int CriticalRate
        //{
        //    get { return criticalRate; }
        //    set { criticalRate = value; }
        //}
        //int criticalRatio = 0;

        //public int CriticalRatio
        //{
        //    get { return criticalRatio; }
        //    set { criticalRatio = value; }
        //}
        //int attackSpeed = 0;

        //public int AttackSpeed
        //{
        //    get { return attackSpeed; }
        //    set { attackSpeed = value; }
        //}
        //int hair = 0;

        //public int Hair
        //{
        //    get { return hair; }
        //    set { hair = value; }
        //}
        //int hairColor = 0;

        //public int HairColor
        //{
        //    get { return hairColor; }
        //    set { hairColor = value; }
        //}
        //int eye = 0;

        //public int Eye
        //{
        //    get { return eye; }
        //    set { eye = value; }
        //}
        int weapon = 0;

        public int Weapon
        {
            get { return weapon; }
            set { weapon = value; }
        }
        int shield = 0;

        public int Shield
        {
            get { return shield; }
            set { shield = value; }
        }
        int headtop = 0;

        public int Headtop
        {
            get { return headtop; }
            set { headtop = value; }
        }
        int headmiddle = 0;

        public int Headmiddle
        {
            get { return headmiddle; }
            set { headmiddle = value; }
        }
        int headbottom = 0;

        public int Headbottom
        {
            get { return headbottom; }
            set { headbottom = value; }
        }
        int mount = 0;

        public int Mount
        {
            get { return mount; }
            set { mount = value; }
        }
        int root = 0;

        public int Root
        {
            get { return root; }
            set { root = value; }
        }

        int pet = 0;

        public int Pet
        {
            get { return pet; }
            set { pet = value; }
        }

        private int channel = 1;
        public int Channel
        {
            get { return channel; }
            set { channel = value; }
        }

        private int mainId = 1;
        public int MainId
        {
            get { return mainId; }
            set { mainId = value; }
        }

    }
}
