

namespace ZhangCang.FundamentalConstants
{
    using System;
    using System.Collections.Generic;

    public static class AtomInfo
    {
        // 用字典存储元素符号与原子序数的映射
        private static readonly Dictionary<string, AtomTable> symbolToAtom = new Dictionary<string, AtomTable>
        {
            { "x", new AtomTable(0, "x", "ghost", 0.0)  },
            { "h", new AtomTable(1, "h", "hydrogen", 1.00783) },
            { "he", new AtomTable(2, "he", "helium", 4.002602) },
            { "li", new AtomTable(3, "li", "lithium", 6.94) },
            { "be", new AtomTable(4, "be", "beryllium", 9.0121831) },
            { "b", new AtomTable(5, "b", "boron", 10.81) },
            { "c", new AtomTable(6, "c", "carbon", 12.000) },
            { "n", new AtomTable(7, "n", "nitrogen", 14.00307) },
            { "o", new AtomTable(8, "o", "oxygen", 15.99491) },
            { "f", new AtomTable(9, "f", "fluorine", 18.99840316) },
            { "ne", new AtomTable(10, "ne", "neon", 20.1797) },
            { "na", new AtomTable(11, "na", "sodium", 22.98976928) },
            { "mg", new AtomTable(12, "mg", "magnesium", 24.305) },
            { "al", new AtomTable(13, "al", "aluminum", 26.9815385) },
            { "si", new AtomTable(14, "si", "silicon", 28.085) },
            { "p", new AtomTable(15, "p", "phosphorus", 30.97376199) },
            { "s", new AtomTable(16, "s", "sulfur", 32.06) },
            { "cl", new AtomTable(17, "cl", "chlorine", 35.45) },
            { "ar", new AtomTable(18, "ar", "argon", 39.948) },
            { "k", new AtomTable(19, "k", "potassium", 39.0983) },
            { "ca", new AtomTable(20, "ca", "calcium", 40.078) },
            { "sc", new AtomTable(21, "sc", "scandium", 44.955908) },
            { "ti", new AtomTable(22, "ti", "titanium", 47.867) },
            { "v", new AtomTable(23, "v", "vanadium", 50.9415) },
            { "cr", new AtomTable(24, "cr", "chromium", 51.9961) },
            { "mn", new AtomTable(25, "mn", "manganese", 54.938044) },
            { "fe", new AtomTable(26, "fe", "iron", 55.845) },
            { "co", new AtomTable(27, "co", "cobalt", 58.933194) },
            { "ni", new AtomTable(28, "ni", "nickel", 58.6934) },
            { "cu", new AtomTable(29, "cu", "copper", 63.546) },
            { "zn", new AtomTable(30, "zn", "zinc", 65.38) },
            { "ga", new AtomTable(31, "ga", "gallium", 69.723) },
            { "ge", new AtomTable(32, "ge", "germanium", 72.630) },
            { "as", new AtomTable(33, "as", "arsenic", 74.921595) },
            { "se", new AtomTable(34, "se", "selenium", 78.971) },
            { "br", new AtomTable(35, "br", "bromine", 79.904) },
            { "kr", new AtomTable(36, "kr", "krypton", 83.798) },
            { "rb", new AtomTable(37, "rb", "rubidium", 85.4678) },
            { "sr", new AtomTable(38, "sr", "strontium", 87.62) },
            { "y", new AtomTable(39, "y", "yttrium", 88.90584) },
            { "zr", new AtomTable(40, "zr", "zirconium", 91.224) },
            { "nb", new AtomTable(41, "nb", "niobium", 92.90637) },
            { "mo", new AtomTable(42, "mo", "molybdenum", 95.95) },
            { "tc", new AtomTable(43, "tc", "technetium", 98) },
            { "ru", new AtomTable(44, "ru", "ruthenium", 101.07) },
            { "rh", new AtomTable(45, "rh", "rhodium", 102.90550) },
            { "pd", new AtomTable(46, "pd", "palladium", 106.42) },
            { "ag", new AtomTable(47, "ag", "silver", 107.8682) },
            { "cd", new AtomTable(48, "cd", "cadmium", 112.414) },
            { "in", new AtomTable(49, "in", "indium", 114.818) },
            { "sn", new AtomTable(50, "sn", "tin", 118.710) },
            { "sb", new AtomTable(51, "sb", "antimony", 121.760) },
            { "te", new AtomTable(52, "te", "tellurium", 127.60) },
            { "i", new AtomTable(53, "i", "iodine", 126.90447) },
            { "xe", new AtomTable(54, "xe", "xenon", 131.293) }
        };

        /// <summary>
        /// 根据元素符号得到原子序数
        /// </summary>
        /// <param name="symbol">元素符号</param>
        /// <returns>原子序数</returns>
        public static int SymbolToNumber(string symbol)
        {
            symbol = symbol.ToLower();
            if (symbolToAtom.ContainsKey(symbol))
            {
                return symbolToAtom[symbol].Number;
            }
            else
            {
                throw new ArgumentException($"Unknown symbol: {symbol}");
            }
        }

        /// <summary>
        /// 根据原子序数得到元素符号
        /// </summary>
        /// <param name="number">原子序数</param>
        /// <returns>元素符号</returns>
        public static string NumberToSymbol(int number)
        {
            foreach (var atom in symbolToAtom.Values)
            {
                if (atom.Number == number)
                {
                    return atom.Symbol;
                }
            }
            throw new ArgumentException($"Unknown atomic number: {number}");
        }

        /// <summary>
        /// 根据原子序数得到平均原子质量
        /// </summary>
        /// <param name="number">原子序数</param>
        /// <returns>原子质量</returns>
        public static double NumberToMass(int number)
        {
            foreach (var atom in symbolToAtom.Values)
            {
                if (atom.Number == number)
                {
                    return atom.Mass;
                }
            }
            throw new ArgumentException($"Unknown atomic number: {number}");
        }

        /// <summary>
        /// 根据元素符号得到元素名字
        /// </summary>
        /// <param name="symbol">元素符号</param>
        /// <returns>原子序数</returns>
        public static string SymbolToName(string symbol)
        {
            symbol = symbol.ToLower();
            if (symbolToAtom.ContainsKey(symbol))
            {
                return symbolToAtom[symbol].Name;
            }
            else
            {
                throw new ArgumentException($"Unknown symbol: {symbol}");
            }
        }

        /// <summary>
        /// 根据元素符号得到平均原子质量
        /// </summary>
        /// <param name="symbol">元素符号</param>
        /// <returns>原子质量</returns>
        public static double SymbolToMass(string symbol)
        {
            symbol = symbol.ToLower();
            if (symbolToAtom.ContainsKey(symbol))
            {
                return symbolToAtom[symbol].Mass;
            }
            else
            {
                throw new ArgumentException($"Unknown symbol: {symbol}");
            }
        }
    }

    public struct AtomTable
    {
        public int Number { get; }
        public string Symbol { get; }
        public string Name { get; }
        public double Mass { get; }

        public AtomTable(int number, string symbol, string name, double mass)
        {
            Number = number;
            Symbol = symbol;
            Name = name;
            Mass = mass;
        }
    }

    public readonly record struct Atom(string symbol)
    {
        public int Number => AtomInfo.SymbolToNumber(symbol);
        public string name => AtomInfo.SymbolToName(symbol);
        public double Mass => AtomInfo.SymbolToMass(symbol);
    }




}
