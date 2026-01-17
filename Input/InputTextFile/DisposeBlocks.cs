using System;
using System.Collections.Generic;
using System.Text;
using ZhangCang.DataPool;

namespace ZhangCang.Input.InputTextFile
{
    internal class DisposeBlocks
    {
        private readonly List<Block> blocks;

        // Change from auto-property to private field with property for mutable struct workaround
        private MoleculeSpecification moleculeSpecification;
        public MoleculeSpecification MoleculeSpecification
        {
            get => moleculeSpecification;
            private set => moleculeSpecification = value;
        }

        public DisposeBlocks(List<Block> blocks)
        {
            this.blocks = blocks;
            moleculeSpecification = new MoleculeSpecification();
        }

        public void Run()
        {
            foreach (var block in blocks)
            {
                switch (block.Name.ToLower())
                {
                    case "c&m":
                        ChargeMultiplicityParser cm = new ChargeMultiplicityParser(block);
                        cm.Run();
                        moleculeSpecification.Charges= cm.Charges!;
                        moleculeSpecification.Multiplicities= cm.Multiplicities!;
                        break;
                    case "geometry":
                        GeometryParser gp = new GeometryParser(block);
                        gp.Run();
                        moleculeSpecification.Cartesian = gp.Cartesian;
                        moleculeSpecification.NumberOfAtoms = gp.Cartesian.Atoms.Length;
                        break;
                    default:
                        break;
                }
            }
        }













    }
}
