using System;
using System.Collections.Generic;
using System.Text;

namespace ZhangCang.Input.InputTextFile
{
    internal class ChargeMultiplicityParser
    {
        public int[]? Charges { get; private set; }
        public int[]? Multiplicities { get; private set; }

        private Block block;

        public ChargeMultiplicityParser(Block block)
        {
            this.block = block;
            Charges = null;
            Multiplicities = null;
        }

        public void Run()
        {
            if (block.Name.ToLower() != "c&m")
                return;

            string str = block.Lines[0];

            // Step 1: Split the input string by semicolon
            string[] parts = str.Split(';');


            // Step 2: Initialize arrays to store charge and spin multiplicity
            Charges = new int[parts.Length];
            Multiplicities = new int[parts.Length];

            // Step 3: Loop through the parts and split them into charge and spin multiplicity
            for (int i = 0; i < parts.Length; i++)
            {
                string[] values = parts[i].Split(" ",StringSplitOptions.RemoveEmptyEntries);
                Charges[i] = int.Parse(values[0]);  // Convert charge to integer
                Multiplicities[i] = int.Parse(values[1]);  // Convert spin multiplicity to integer
            }

            if(Charges==null || Multiplicities== null)
            {
                Console.WriteLine("Failed to parse charge and multiplicity.");
                Console.WriteLine("ZhangCang.Input.InputTextFile.ChargeMultiplicityParser.Run() Error");
                Environment.Exit(1);  // 退出程序，非正常退出状态为1
            }
        }




    }
}
