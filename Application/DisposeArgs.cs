using System;
using System.Collections.Generic;
using System.Text;

namespace ZhangCang.Application
{
    internal class DisposeArgs
    {
        private string[] args;
        private ContextPackage? contextPackage;
        public ContextPackage? ContextPackage { get => contextPackage; set => contextPackage = value; }

        public DisposeArgs(string[] args)
        {
            this.args = args;
        }

        public void Run()
        {
            try
            {
                contextPackage = ParseArguments(args);

                Console.WriteLine($"Input : {contextPackage.InputFilePath}");
                Console.WriteLine($"Output: {contextPackage.OutputFilePath}");

            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                PrintUsage();
            }
        }

        private ContextPackage ParseArguments(string[] args)
        {
            if (args.Length == 0 || args.Length > 2)
            {
                throw new ArgumentException("Invalid number of arguments.");
            }

            string inputPath = args[0];

            // ---------- 输入文件检查 ----------
            if (!inputPath.EndsWith(".zhang", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Input file must have .zhang extension.");
            }

            if (!File.Exists(inputPath))
            {
                throw new ArgumentException($"Input file not found: {inputPath}");
            }

            string outputPath;

            // ---------- 输出文件处理 ----------
            if (args.Length == 1)
            {
                // 自动生成输出文件名
                outputPath = Path.ChangeExtension(inputPath, ".cang");
            }
            else
            {
                outputPath = args[1];

                if (!outputPath.EndsWith(".cang", StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("Output file must have .cang extension.");
                }
            }

            return new ContextPackage(
                Path.GetFullPath(inputPath),
                Path.GetFullPath(outputPath)
            );
        }

        private void PrintUsage()
        {
            Console.WriteLine();
            Console.WriteLine("Usage:");
            Console.WriteLine("  ZhangCang <input.zhang>");
            Console.WriteLine("  ZhangCang <input.zhang> <output.cang>");
            Console.WriteLine();
            Console.WriteLine("Rules:");
            Console.WriteLine("  - Input file extension must be .zhang");
            Console.WriteLine("  - Output file extension must be .cang");
            Console.WriteLine("  - If output is omitted, it is generated automatically");
        }









    }
}
