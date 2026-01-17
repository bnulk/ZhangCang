using System;
using System.Collections.Generic;
using System.Text;

namespace ZhangCang.DataPool
{
    internal class GlobalData
    {
        // 用来存储不同类型数据的字典
        public static Dictionary<string, object> Data = new Dictionary<string, object>();
                

        // 初始化默认数据
        static GlobalData()
        {
            //分子规格
            Data["MoleculeSpecification"] = new MoleculeSpecification();
        }
    }
}
