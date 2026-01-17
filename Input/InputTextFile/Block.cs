using System;
using System.Collections.Generic;
using System.Text;

namespace ZhangCang.Input.InputTextFile
{
    /// <summary>
    /// 表示一组具有名称的文本行
    /// Represents a named block of text lines.
    /// </summary>
    internal class Block
    {
        public string Name { get; }
        public List<string> Lines { get; } = new();

        public Block(string name)
        {
            Name = name;
        }
    }
}
