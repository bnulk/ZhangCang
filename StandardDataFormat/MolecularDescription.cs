using ZhangCang.FundamentalConstants;

namespace ZhangCang
{
    /// <summary>
    /// 坐标单位类型
    /// </summary>
    public enum CoordinateUnits
    {
        AtomicUnit,
        AngstromDegree
    }

    /// <summary>
    /// 分层类型
    /// </summary>
    public enum LayerType
    {
        High,
        Middle,
        Low
    }

    /// <summary>
    /// 分子规格
    /// </summary>
    [Serializable]
    public struct MoleculeSpecification
    {
        /// <summary>
        /// 原子个数
        /// </summary>
        public int NumberOfAtoms;

        /// <summary>
        /// 电荷
        /// </summary>
        public int[] Charges;

        /// <summary>
        /// 自旋多重度
        /// </summary>
        public int[] Multiplicities;

        /// <summary>
        /// 坐标采用的单位制
        /// </summary>
        public CoordinateUnits CoordinateUnits;

        /// <summary>
        /// 输入的笛卡尔坐标
        /// </summary>
        public Cartesian Cartesian;

        /// <summary>
        /// 冻结的原子标号
        /// </summary>
        public int[]? Freeze;

        /// <summary>
        /// 分层标识
        /// </summary>
        public List<LayerType> MarkOfLayer;

        public MoleculeSpecification()
        {
            NumberOfAtoms = 0;
            Cartesian = new Cartesian();
            Charges = new int[1];
            Multiplicities = new int[1];
            Freeze = null;
            MarkOfLayer = new List<LayerType>();
        }
    }


    /// <summary>
    /// ZMatrix信息
    /// </summary>
    [Serializable]
    public struct ZMatrix
    {
        /// <summary>
        /// 是否存在ZMatrix信息
        /// </summary>
        public bool IsExist;

        /// <summary>
        /// 原子数组
        /// </summary>
        public Atom[] Atoms;

        /// <summary>
        /// 内坐标的连接信息
        /// </summary>
        public int[,] ConnectionInfo;

        /// <summary>
        /// 内坐标的连接信息的值
        /// </summary>
        public double[,] ConnectionInfoValue;

        /// <summary>
        /// 内坐标的参数名称数组
        /// </summary>
        public string[]? ParaName;

        /// <summary>
        /// 内坐标的参数值数组
        /// </summary>
        public double[]? ParaValue;

        public ZMatrix()
        {
            IsExist = false;
            Atoms = new Atom[1] { new Atom("H") };
            ConnectionInfo = new int[0, 0];
            ConnectionInfoValue = new double[0, 0];
            ParaName = null;
            ParaValue = null;
        }
    }

    /// <summary>
    /// 笛卡尔坐标信息
    /// </summary>
    public struct Cartesian
    {
        /// <summary>
        /// 是否存在笛卡尔坐标信息
        /// </summary>
        public bool IsExist;

        /// <summary>
        /// 原子数组
        /// </summary>
        public Atom[] Atoms;

        /// <summary>
        /// 笛卡尔坐标数组
        /// </summary>
        public double[,] Cartesian3;

        public Cartesian()
        {
            IsExist = false;
            Atoms = new Atom[1] { new Atom("H") };
            Cartesian3 = new double[0, 0];
        }
    }






}
