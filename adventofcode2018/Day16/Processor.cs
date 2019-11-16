using System.Collections.Generic;
using System.Linq;

namespace adventofcode2018.Day16
{
    internal class Processor
    {
        private readonly Dictionary<int, IInstruction> instructions;

        public Processor(Dictionary<int, IInstruction> instructions)
        {
            this.instructions = instructions;
        }

        public Register Execute(IEnumerable<string> input)
        {
            var lines = input.ToList();
            var index = FindStartingIndex(lines);

            var registry = new Register(0, 0, 0, 0);
            for (var i = index; i < lines.Count; i++)
            {
                var parts = lines[i].Split(' ');
                var opcode = int.Parse(parts[0]);
                var a = int.Parse(parts[1]);
                var b = int.Parse(parts[2]);
                var c = int.Parse(parts[3]);

                registry = instructions[opcode].Execute(registry, a, b, c);
            }

            return registry;
        }

        private int FindStartingIndex(List<string> lines)
        {
            var index = 0;
            while (lines[index].StartsWith("Before"))
            {
                index += 4;
            }

            index++;
            index++;
            return index;
        }
    }
}
