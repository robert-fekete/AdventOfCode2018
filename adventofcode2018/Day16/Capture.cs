using System.Collections.Generic;
using System.Linq;

namespace adventofcode2018.Day16
{
    internal class Capture
    {
        private readonly Register before;
        private readonly Register after;
        private readonly int opcode;
        private readonly int a;
        private readonly int b;
        private readonly int c;

        public Capture(Register before, Register after, int opcode, int a, int b, int c)
        {
            this.before = before;
            this.after = after;
            this.opcode = opcode;
            this.a = a;
            this.b = b;
            this.c = c;
        }

        public IEnumerable<IInstruction> GetMatchingInstructions(IEnumerable<IInstruction> instructions)
        {
            var matcing = instructions.Where(i => i.Execute(before, a, b, c) == after);
            return matcing;
        }
    }
}
