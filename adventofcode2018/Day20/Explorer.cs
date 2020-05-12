using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adventofcode2018.Day20
{
    internal class Explorer
    {
        public Graph GetGraph(string input)
        {

        }

        private int GetLongestBranchRec(string input, int position, (int, int) coordinates, int depth, List<int> endings, HashSet<(int, int)> visited)
        {
            var origin = coordinates;
            var currentCoordinates = coordinates;
            var branches = new List<int>();
            var currentLength = 0;
            var loop = false;
            while (position < input.Length)
            {
                if (input[position] == '(')
                {
                    var endPosition = GetBranchEndPosition(input, position);
                    var branchLength = endPosition - position - 1;
                    var branch = input.Substring(position + 1, branchLength - 1);
                    var branchValue = GetLongestBranchRec(branch, 0, currentCoordinates, currentLength + depth, endings, visited);
                    position = endPosition;
                    currentLength += branchValue;
                }
                else if (input[position] == '|')
                {
                    if (!loop)
                    {
                        branches.Add(currentLength);
                    }
                    currentCoordinates = coordinates;
                    currentLength = 0;
                    position++;
                    loop = false;
                }
                else if (input[position] == ')')
                {
                    throw new InvalidOperationException("Shouldn't face ')'");
                }
                else if (new[] { 'N', 'W', 'S', 'E' }.Contains(input[position]))
                {
                    if (input[position] == 'N')
                    {
                        currentCoordinates = (currentCoordinates.Item1, currentCoordinates.Item2 - 1);
                    }
                    else if (input[position] == 'S')
                    {
                        currentCoordinates = (currentCoordinates.Item1, currentCoordinates.Item2 + 1);
                    }
                    else if (input[position] == 'W')
                    {
                        currentCoordinates = (currentCoordinates.Item1 - 1, currentCoordinates.Item2);
                    }
                    else if (input[position] == 'E')
                    {
                        currentCoordinates = (currentCoordinates.Item1 + 1, currentCoordinates.Item2);
                    }
                    if (visited.Contains(currentCoordinates))
                    {
                        if (!loop)
                        {
                            branches.Add(currentLength);
                            loop = true;
                        }
                    }
                    visited.Add(currentCoordinates);
                    position++;
                    currentLength++;
                }
                else
                {
                    throw new InvalidOperationException("Invalid character");
                }
            }
            branches.Add(currentLength);

            if (branches.Contains(0))
            {
                var maxEnding = branches.Max();
                endings.Add(maxEnding + depth);
                return 0;
            }
            else
            {
                return branches.Max();
            }
        }
    }
}
