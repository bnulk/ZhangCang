using System;
using System.Collections.Generic;
using System.Text;

namespace ZhangCang.Application
{
    public sealed class ContextPackage
    {
        public string InputFilePath { get; }
        public string OutputFilePath { get; }

        public ContextPackage(string inputFilePath, string outputFilePath)
        {
            InputFilePath = inputFilePath;
            OutputFilePath = outputFilePath;
        }
    }

}
