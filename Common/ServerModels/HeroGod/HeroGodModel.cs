using DataProperty;
using System.Collections.Generic;
using System.Linq;

namespace ServerModels
{
    public class HeroGodModel
    {
        private List<int> godType;

        public List<int> GodType
        {
            get => godType;
        }

        public int HeroId { get; private set; }

        public HeroGodModel(Data data)
        {
            BindData(data);
        }

        public void BindData(Data data)
        {
            HeroId = data.ID;

            godType = data.GetString("GodType").Split('|').ToList().ConvertAll(x => int.Parse(x));
        }

        public bool HaveTheGodType(int godType)
        {
            return this.godType.Contains(godType);
        }

        /// <summary>
        /// 返回当前神袛类型index
        /// </summary>
        /// <param name="iGodType"></param>
        /// <returns></returns>
        public int IndexGodType(int iGodType)
        {
            return godType.IndexOf(iGodType);
        }

        /// <summary>
        /// 校验神袛类型是否已经达到最大
        /// </summary>
        /// <param name="iGodType"></param>
        /// <param name="iNextStage">下一个神将阶段 没有为 0</param>
        /// <returns>true 达到最大 false未达到最大</returns>
        public bool CheckGodTypeIsMax(int iGodType, out int iNextStage)
        {
            iNextStage = 0;
            bool bIsMax = true;

            do
            {
                if (GodType.Count <= 0)
                {
                    break;
                }
            
                if (iGodType == 0)
                {
                    iNextStage = GodType[0];
                    bIsMax = false;
                    break;
                }
            
                int iIndex = IndexGodType(iGodType);
                if (GodType.Count > iIndex + 1)
                {
                    iIndex++;
                    iNextStage = godType[iIndex];
                    bIsMax = false;
                    break;
                }
                
            } while (false);

            return bIsMax;
        }

        /// <summary>
        /// 根据坐标返回神袛类型
        /// </summary>
        /// <param name="iIndex"></param>
        /// <returns></returns>
        public int GetGodType(int iIndex)
        {
            if (iIndex < 0)
            {
                return 0;
            }
            else if (iIndex >= GodType.Count)
            {
                iIndex = GodType.Count - 1;
            }

            return GodType[iIndex];
        }
    }
}
