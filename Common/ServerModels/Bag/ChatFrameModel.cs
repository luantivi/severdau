using DataProperty;
using EnumerateUtility;

namespace ServerModels
{
    public class ChatFrameModel
    {
        public int Id { get; set; }
        public  MainType MainType { get; set; }
        public int TypeId { get; set; }
        public Data Data { get; set; }
    }
}
