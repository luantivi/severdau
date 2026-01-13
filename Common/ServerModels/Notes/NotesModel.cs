using DataProperty;
using EnumerateUtility;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace ServerModels
{
    [DataContract]
    public class NotesModel
    {
        [DataMember(Order = 0, IsRequired = true)]
        public int Time { get; set; }

        [DataMember(Order = 1, IsRequired = true)]
        public List<string> List = new List<string>();

        [DataMember(Order = 2, IsRequired = true)]
        public int Uid { get; set; }
    }

    public class NotesConfig
    {
        public NotesType Type;
        public int ShowCount;
        public int SaveCount;
        public NotesConfig(Data data)
        {
            Type = (NotesType)data.ID;
            ShowCount = data.GetInt("ShowCount");
            SaveCount = data.GetInt("SaveCount");
        }
    }
}
