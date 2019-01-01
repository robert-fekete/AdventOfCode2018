using System.Collections.Generic;
using System.Linq;
using adventofcode2018.Day16.Instructions;

namespace adventofcode2018.Day16
{
    internal class InstructionCollection
    {
        private readonly IInstruction[] instructions = new IInstruction[]
        {
            new AddRegister(),
            new AddImmediate(),
            new MultiplyRegister(),
            new MultiplyImmediate(),
            new BitwiseAndRegister(),
            new BitwiseAndImmediate(),
            new BitwiseOrRegister(),
            new BitwiseOrImmediate(),
            new AssignmentRegister(),
            new AssignmentImmediate(),
            new GreaterThanImmediateRegister(),
            new GreaterThanRegisterImmediate(),
            new GreaterThanRegisterRegister(),
            new EqualityImmediateRegister(),
            new EqualityRegisterImmediate(),
            new EqualityRegisterRegister()
        };

        public int CountInstructionsAboveMatchTreshold(IEnumerable<Capture> captures, int threshold)
        {
            return captures.Where(c => c.GetMatchingInstructions(instructions).Count() >= threshold).Count();
        }
    }
}
