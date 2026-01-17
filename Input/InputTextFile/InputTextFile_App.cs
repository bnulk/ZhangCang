using System;
using System.Collections.Generic;
using System.Text;
using ZhangCang.DataPool;

namespace ZhangCang.Input.InputTextFile
{
    internal class InputTextFile_App
    {
        private readonly string inputFilePath;
        private List<Block>? blocks;

        public MoleculeSpecification? MoleculeSpecification { get; private set; }


        public InputTextFile_App(string inputFilePath) 
        {
            this.inputFilePath = inputFilePath;
        }
        

        public void Run()
        {
            ReadInputFile2Blocks inputFile2Blocks = new ReadInputFile2Blocks(inputFilePath);
            inputFile2Blocks.Run();
            blocks = inputFile2Blocks.Blocks;

            DisposeBlocks disposeBlocks= new DisposeBlocks(blocks!);
            disposeBlocks.Run();
            MoleculeSpecification = disposeBlocks.MoleculeSpecification;
        }



    }
}
