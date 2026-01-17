using System;
using System.Collections.Generic;
using System.Text;

namespace ZhangCang.Input.InputTextFile
{
    internal class ReadInputFile2Blocks
    {
        string inputFilePath;

        internal List<Block>? Blocks { get; set; }

        

        public ReadInputFile2Blocks(string inputFilePath)
        {
            this.inputFilePath = inputFilePath;
            Blocks = null;
        }

        public void Run()
        {
            using var reader = new StreamReader(inputFilePath);
            Blocks = Parse(reader);
        }

        private List<Block> Parse(TextReader reader)
        {
            var blocks = new List<Block>();
            Block? current = null;

            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                line = line.Trim();
                if (line.Length == 0)
                    continue;

                if (line.StartsWith("<") && line.EndsWith(">") && !line.StartsWith("</"))
                {
                    string tagName = line[1..^1].Trim();
                    current = new Block(tagName);
                    blocks.Add(current);
                    continue;
                }

                if (line.StartsWith("</"))
                {
                    current = null;
                    continue;
                }

                current?.Lines.Add(line);
            }

            return blocks;
        }











    }
}
