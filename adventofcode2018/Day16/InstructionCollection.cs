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

        public Dictionary<int, IInstruction> GetInstructionMapping(IEnumerable<Capture> captures)
        {
            var mapping = GetInitialMapping();

            // Limiting based on captures
            foreach (var capture in captures)
            {
                var matchingSet = new List<IInstruction>();
                foreach (var instruction in mapping[capture.Opcode])
                {
                    if (capture.IsMatch(instruction))
                    {
                        matchingSet.Add(instruction);
                    }
                }
                mapping[capture.Opcode] = matchingSet;
            }

            // Fixing instructions based on other existing pairing
            while(mapping.Any(kvp => kvp.Value.Count > 1))
            {
                foreach (var current in mapping)
                {
                    if (current.Value.Count == 1)
                    {
                        var instruction = current.Value[0];
                        foreach(var other in mapping)
                        {
                            if (other.Key == current.Key)
                            {
                                continue;
                            }
                            if (other.Value.Contains(instruction))
                            {
                                other.Value.Remove(instruction);
                            }
                        }
                    }
                }
            }

            return mapping.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.First());
        }

        private Dictionary<int, List<IInstruction>> GetInitialMapping()
        {
            var mapping = new Dictionary<int, List<IInstruction>>();
            for (int i = 0; i < instructions.Length; i++)
            {
                mapping[i] = instructions.ToList();
            }

            return mapping;
        }
    }
}
