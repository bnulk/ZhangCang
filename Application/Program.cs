using System;
using ZhangCang.DataPool;
using ZhangCang.Input.InputTextFile;

namespace ZhangCang.Application
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DisposeArgs disposeArgs = new DisposeArgs(args);
            disposeArgs.Run();
            ContextPackage? contextPackage = disposeArgs.ContextPackage;

            if (contextPackage != null)
            {
                InputTextFile_App inputTextFile_App = new InputTextFile_App(contextPackage.InputFilePath);
                inputTextFile_App.Run();
                GlobalData.Data["MoleculeSpecification"] = inputTextFile_App.MoleculeSpecification!;
            }       

        }

        
























    }
}
