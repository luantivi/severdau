using DataProperty;
using EnumerateUtility;

namespace ServerModels
{
    public class FaceFrameModel
    {
        public int Id { get; set; }
        public int TypeId { get; set; }
        public  MainType MainType { get; set; }
        public Data Data { get; set; }
    }
}
