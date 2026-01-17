using System.Text.RegularExpressions;
using ZhangCang.DataPool;
using ZhangCang.FundamentalConstants;


namespace ZhangCang.Input.InputTextFile
{
    internal class GeometryParser
    {
        private Block block;

        private Cartesian cartesian;

        public GeometryParser(Block block)
        {
            this.block = block;
            cartesian.IsExist = true;
            cartesian.Atoms = new Atom[block.Lines.Count];
            cartesian.Cartesian3 = new double[block.Lines.Count, 3];
        }
        public Cartesian Cartesian { get => cartesian; set => cartesian = value; }

        public void Run()
        {
            if (block.Name.ToLower() != "geometry")
                return;

            bool isCartesian = true; // 默认是笛卡尔坐标

            if (block.Lines[0].Trim().Length<4)
                isCartesian = false;

            if (isCartesian)
            {
                ReadCartesian();
            }
            else
            {
                ReadZmatrix();
            }
        }


        private void ReadCartesian()
        {
            int i = 0;
            string atomSymbol = "x";
            int atomicNumber = 0;

            foreach (var line in block.Lines)
            {
                // 拆分每一行，根据空格分隔
                var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                // 解析每个部分，创建 AtomSite 对象

                // 尝试将 parts[0] 解析为整数
                bool isNumeric = int.TryParse(parts[0], out atomicNumber);
                atomSymbol= AtomInfo.NumberToSymbol(atomicNumber);

                if (!isNumeric)
                {
                    atomSymbol = parts[0];
                }
                
                // 添加到 AtomSite 列表
                cartesian.Atoms[i] = new Atom(atomSymbol);
                cartesian.Cartesian3[i,0] = double.Parse(parts[1]);
                cartesian.Cartesian3[i,1] = double.Parse(parts[2]);
                cartesian.Cartesian3[i,2] = double.Parse(parts[3]);

                i++;
            }
        }

        private void ReadZmatrix()
        {
            ///初始化
            ZMatrix zMatrix = new ZMatrix();

            if (block.Lines[block.Lines.Count-1].Split(new char[] { ' ', '=' }, StringSplitOptions.RemoveEmptyEntries).Length > 3)
            {
                zMatrix = ReadOnePartZmatrix();
            }
            else
            {
                zMatrix = ReadTwoPartZmatrix();
            }

            /*  标准做法
            ToolsBox.CoordinateTransformation.ZMatrixForm zMatrixForm = new ToolsBox.CoordinateTransformation.ZMatrixForm(zMatrix);            
            cartesian.Atoms = zMatrix.Atoms;
            cartesian.Cartesian3 = zMatrixForm.Cartesian3;
            */

            ToolsBox.CoordinateTransformation.InternalCoordinate2Cartesian internalCoordinate2Cartesian
                = new ToolsBox.CoordinateTransformation.InternalCoordinate2Cartesian(zMatrix);
            cartesian.Atoms = zMatrix.Atoms;
            cartesian.Cartesian3 = internalCoordinate2Cartesian.Cartesian3;

        }

        private ZMatrix ReadOnePartZmatrix()
        {
            ZMatrix zMatrix_ = new ZMatrix();
            int numberOfAtoms = block.Lines.Count;
            zMatrix_.Atoms = new Atom[numberOfAtoms];
            zMatrix_.ParaName = new string[3 * numberOfAtoms - 6];
            zMatrix_.ParaValue = new double[3 * numberOfAtoms - 6];
            zMatrix_.ConnectionInfo = new int[numberOfAtoms, 3];
            zMatrix_.ConnectionInfoValue = new double[numberOfAtoms, 3];

            //读取zMatrix中的键连信息
            int atomicNumber;
            string[] everyRow;
            int startAngleSupplementaryDifference = numberOfAtoms - 3;
            int startDihedralAngleSupplementaryDifference = numberOfAtoms * 2 - 6;
            string[,] tmpConnectionInfoValue = new string[numberOfAtoms, 3];                                        //键连信息值。在读分子说明时，存贮参数名。后面再用参数值取代。

            for (int i = 0; i < numberOfAtoms; i++)
            {
                everyRow = Regex.Split(block.Lines[i].Trim(), "\\s+", RegexOptions.IgnoreCase);
                switch (i)
                {
                    case 0:
                        if (int.TryParse(everyRow[0], out atomicNumber))
                        {
                            zMatrix_.Atoms[i] = new Atom(AtomInfo.NumberToSymbol(atomicNumber));
                        }
                        else
                        {
                            zMatrix_.Atoms[i] = new Atom(everyRow[0].ToLower());
                        }
                        zMatrix_.ConnectionInfo[i, 0] = 0;
                        zMatrix_.ConnectionInfo[i, 1] = 0;
                        zMatrix_.ConnectionInfo[i, 2] = 0;

                        zMatrix_.ConnectionInfoValue[i, 0] = 0;
                        zMatrix_.ConnectionInfoValue[i, 1] = 0;
                        zMatrix_.ConnectionInfoValue[i, 2] = 0;
                        break;
                    case 1:
                        if (int.TryParse(everyRow[0], out atomicNumber))
                        {
                            zMatrix_.Atoms[i] = new Atom(AtomInfo.NumberToSymbol(atomicNumber));
                        }
                        else
                        {
                            zMatrix_.Atoms[i] = new Atom(everyRow[0].ToLower());
                        }
                        zMatrix_.ConnectionInfo[i, 0] = Convert.ToInt32(everyRow[1]) - 1;
                        zMatrix_.ConnectionInfo[i, 1] = 0;
                        zMatrix_.ConnectionInfo[i, 2] = 0;

                        zMatrix_.ConnectionInfoValue[i, 0] = Convert.ToDouble(everyRow[2]);
                        zMatrix_.ConnectionInfoValue[i, 1] = 0;
                        zMatrix_.ConnectionInfoValue[i, 2] = 0;
                        break;
                    case 2:
                        if (int.TryParse(everyRow[0], out atomicNumber))
                        {
                            zMatrix_.Atoms[i] = new Atom(AtomInfo.NumberToSymbol(atomicNumber));
                        }
                        else
                        {
                            zMatrix_.Atoms[i] = new Atom(everyRow[0].ToLower());
                        }
                        zMatrix_.ConnectionInfo[i, 0] = Convert.ToInt32(everyRow[1]) - 1;
                        zMatrix_.ConnectionInfo[i, 1] = Convert.ToInt32(everyRow[3]) - 1;
                        zMatrix_.ConnectionInfo[i, 2] = 0;

                        zMatrix_.ConnectionInfoValue[i, 0] = Convert.ToDouble(everyRow[2]);
                        zMatrix_.ConnectionInfoValue[i, 1] = Convert.ToDouble(everyRow[4]);
                        zMatrix_.ConnectionInfoValue[i, 2] = 0;
                        break;
                    default:
                        if (int.TryParse(everyRow[0], out atomicNumber))
                        {
                            zMatrix_.Atoms[i] = new Atom(AtomInfo.NumberToSymbol(atomicNumber));
                        }
                        else
                        {
                            zMatrix_.Atoms[i] = new Atom(everyRow[0].ToLower());
                        }
                        zMatrix_.ConnectionInfo[i, 0] = Convert.ToInt32(everyRow[1]) - 1;
                        zMatrix_.ConnectionInfo[i, 1] = Convert.ToInt32(everyRow[3]) - 1;
                        zMatrix_.ConnectionInfo[i, 2] = Convert.ToInt32(everyRow[5]) - 1;

                        zMatrix_.ConnectionInfoValue[i, 0] = Convert.ToDouble(everyRow[2]);
                        zMatrix_.ConnectionInfoValue[i, 1] = Convert.ToDouble(everyRow[4]);
                        zMatrix_.ConnectionInfoValue[i, 2] = Convert.ToDouble(everyRow[6]);
                        break;
                }
            }

            return zMatrix_;
        }

        private ZMatrix ReadTwoPartZmatrix()
        {
            ZMatrix zMatrix_ = new ZMatrix();
            int numberOfAtoms = (block.Lines.Count + 6) / 4;
            zMatrix_.Atoms = new Atom[numberOfAtoms];
            zMatrix_.ParaName = new string[3 * numberOfAtoms - 6];
            zMatrix_.ParaValue = new double[3 * numberOfAtoms - 6];
            zMatrix_.ConnectionInfo = new int[numberOfAtoms, 3];
            zMatrix_.ConnectionInfoValue = new double[numberOfAtoms, 3];

            //读取zMatrix中的键连信息
            int atomicNumber;
            string[] everyRow;
            int startAngleSupplementaryDifference = numberOfAtoms - 3;
            int startDihedralAngleSupplementaryDifference = numberOfAtoms * 2 - 6;
            string[,] tmpConnectionInfoValue = new string[numberOfAtoms, 3];                                        //键连信息值。在读分子说明时，存贮参数名。后面再用参数值取代。

            for (int i = 0; i < numberOfAtoms; i++)
            {
                everyRow = Regex.Split(block.Lines[i].Trim(), "\\s+", RegexOptions.IgnoreCase);
                switch (i)
                {
                    case 0:
                        if (int.TryParse(everyRow[0], out atomicNumber))
                        {
                            zMatrix_.Atoms[i] = new Atom(AtomInfo.NumberToSymbol(atomicNumber));
                        }
                        else
                        {
                            zMatrix_.Atoms[i] = new Atom(everyRow[0].ToLower());
                        }
                        zMatrix_.ConnectionInfo[i, 0] = 0;
                        zMatrix_.ConnectionInfo[i, 1] = 0;
                        zMatrix_.ConnectionInfo[i, 2] = 0;
                        break;
                    case 1:
                        if (int.TryParse(everyRow[0], out atomicNumber))
                        {
                            zMatrix_.Atoms[i] = new Atom(AtomInfo.NumberToSymbol(atomicNumber));
                        }
                        else
                        {
                            zMatrix_.Atoms[i] = new Atom(everyRow[0].ToLower());
                        }
                        zMatrix_.ConnectionInfo[i, 0] = Convert.ToInt32(everyRow[1]) - 1;
                        zMatrix_.ConnectionInfo[i, 1] = 0;
                        zMatrix_.ConnectionInfo[i, 2] = 0;

                        zMatrix_.ParaName[i - 1] = everyRow[2];
                        tmpConnectionInfoValue[i, 0] = everyRow[2];
                        break;
                    case 2:
                        if (int.TryParse(everyRow[0], out atomicNumber))
                        {
                            zMatrix_.Atoms[i] = new Atom(AtomInfo.NumberToSymbol(atomicNumber));
                        }
                        else
                        {
                            zMatrix_.Atoms[i] = new Atom(everyRow[0].ToLower());
                        }
                        zMatrix_.ConnectionInfo[i, 0] = Convert.ToInt32(everyRow[1]) - 1;
                        zMatrix_.ConnectionInfo[i, 1] = Convert.ToInt32(everyRow[3]) - 1;
                        zMatrix_.ConnectionInfo[i, 2] = 0;

                        zMatrix_.ParaName[i - 1] = everyRow[2];
                        zMatrix_.ParaName[startAngleSupplementaryDifference + i] = everyRow[4];
                        tmpConnectionInfoValue[i, 0] = everyRow[2];
                        tmpConnectionInfoValue[i, 1] = everyRow[4];
                        break;
                    default:
                        if (int.TryParse(everyRow[0], out atomicNumber))
                        {
                            zMatrix_.Atoms[i] = new Atom(AtomInfo.NumberToSymbol(atomicNumber));
                        }
                        else
                        {
                            zMatrix_.Atoms[i] = new Atom(everyRow[0].ToLower());
                        }
                        zMatrix_.ConnectionInfo[i, 0] = Convert.ToInt32(everyRow[1]) - 1;
                        zMatrix_.ConnectionInfo[i, 1] = Convert.ToInt32(everyRow[3]) - 1;
                        zMatrix_.ConnectionInfo[i, 2] = Convert.ToInt32(everyRow[5]) - 1;

                        zMatrix_.ParaName[i - 1] = everyRow[2];
                        zMatrix_.ParaName[startAngleSupplementaryDifference + i] = everyRow[4];
                        zMatrix_.ParaName[startDihedralAngleSupplementaryDifference + i] = everyRow[6];
                        tmpConnectionInfoValue[i, 0] = everyRow[2];
                        tmpConnectionInfoValue[i, 1] = everyRow[4];
                        tmpConnectionInfoValue[i, 2] = everyRow[6];
                        break;
                }
            }

            string str;
            string[] tmpStr;
            List<string> inputParaName = new List<string>();
            List<double> inputParaValue= new List<double>();

            for (int i = numberOfAtoms; i < block.Lines.Count; i++)
            {
                str = block.Lines[i].Trim();
                if (str.Contains('='))
                {
                    tmpStr = str.Split('=');
                    if (tmpStr.Length == 2)
                    {
                        inputParaName.Add(tmpStr[0].Trim());
                        inputParaValue.Add(Convert.ToDouble(tmpStr[1].Trim()));
                    }
                    else
                    {
                        throw new Exception("Molecular parameter input error.\n" + str + "\n");
                    }
                }
                else
                {
                    tmpStr = Regex.Split(str, "\\s+", RegexOptions.IgnoreCase);
                    if (tmpStr.Length == 2)
                    {
                        inputParaName.Add(tmpStr[0].Trim());
                        inputParaValue.Add(Convert.ToDouble(tmpStr[1].Trim()));
                    }
                    else
                    {
                        throw new Exception("Molecular parameter input error.\n" + str + "\n");
                    }
                }
            }

            //读取zMatrix中的变量
            //在输入文件中，变量部分可以不按顺序给出。

            int cycle = zMatrix_.ParaName.Length;
            bool isDoubleType;
            int indexParaName;
            for (int i = 0; i < zMatrix_.ParaName.Length; i++)
            {
                isDoubleType = double.TryParse(zMatrix_.ParaName[i], out zMatrix_.ParaValue[i]);
                if (isDoubleType == true)
                {
                    zMatrix_.ParaName[i] = "para" + i.ToString();
                }
                else
                {
                    indexParaName = inputParaName.IndexOf(zMatrix_.ParaName[i]);
                    zMatrix_.ParaValue[i] = inputParaValue[indexParaName];
                    inputParaName.RemoveAt(indexParaName);
                    inputParaValue.RemoveAt(indexParaName);
                }
            }

            //获取键连信息值
            startAngleSupplementaryDifference = numberOfAtoms - 3;
            startDihedralAngleSupplementaryDifference = numberOfAtoms * 2 - 6;
            for (int i = 0; i < numberOfAtoms; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    switch (i)
                    {
                        case 0:
                            zMatrix_.ConnectionInfoValue[i, 0] = 0;
                            zMatrix_.ConnectionInfoValue[i, 1] = 0;
                            zMatrix_.ConnectionInfoValue[i, 2] = 0;
                            break;
                        case 1:
                            zMatrix_.ConnectionInfoValue[i, 0] = zMatrix_.ParaValue[i - 1];
                            zMatrix_.ConnectionInfoValue[i, 1] = 0;
                            zMatrix_.ConnectionInfoValue[i, 2] = 0;
                            break;
                        case 2:
                            zMatrix_.ConnectionInfoValue[i, 0] = zMatrix_.ParaValue[i - 1];
                            zMatrix_.ConnectionInfoValue[i, 1] = zMatrix_.ParaValue[startAngleSupplementaryDifference + i];
                            zMatrix_.ConnectionInfoValue[i, 2] = 0;
                            break;
                        default:
                            zMatrix_.ConnectionInfoValue[i, 0] = zMatrix_.ParaValue[i - 1];
                            zMatrix_.ConnectionInfoValue[i, 1] = zMatrix_.ParaValue[startAngleSupplementaryDifference + i];
                            zMatrix_.ConnectionInfoValue[i, 2] = zMatrix_.ParaValue[startDihedralAngleSupplementaryDifference + i];
                            break;
                    }
                }
            }
            return zMatrix_;
        }










        }
    }
