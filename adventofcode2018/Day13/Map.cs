using System;
using System.Collections.Generic;
using System.Linq;

namespace adventofcode2018.Day13
{
    internal class Map
    {
        private readonly int width;
        private readonly int height;
        private int numberOfCarts;
        private readonly Dictionary<(int, int), Node> nodes;

        private int tick = 0;

        public Map(int width, int height, int numberOfCarts, Dictionary<(int, int), Node> nodes)
        {
            this.width = width;
            this.height = height;
            this.numberOfCarts = numberOfCarts;
            this.nodes = nodes;
        }

        public (int, int) PlayUntilFirstCrash()
        {
            while (true)
            {
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        if (nodes.ContainsKey((x, y)))
                        {
                            if (nodes[(x, y)].HasCrash)
                            {
                                return (x, y);
                            }

                            nodes[(x, y)].MoveCarts(tick);
                        }
                    }
                }

                tick++;
            }
        }

        public (int, int) PlayUntilLastCrash()
        {
            while (true)
            {
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        if (nodes.ContainsKey((x, y)))
                        {
                            if (nodes[(x, y)].HasCrash)
                            {
                                numberOfCarts -= nodes[(x, y)].NumberOfCarts;
                            }
                            nodes[(x, y)].MoveCarts(tick);
                        }
                    }
                }

                foreach(var key in nodes.Keys)
                {
                    if (nodes[key].HasCrash)
                    {
                        numberOfCarts -= nodes[key].NumberOfCarts;
                        nodes[key].RemoveCarts();
                    }
                }

                tick++;
                if (numberOfCarts == 1)
                {
                    return nodes.Where(kvp => kvp.Value.NumberOfCarts == 1)
                        .Select(kvp => kvp.Key)
                        .First();
                }
            }
        }

        public void Print()
        {
            for(int y = 0; y < height; y++)
            {
                for(int x = 0; x < width; x++)
                {
                    if (nodes.ContainsKey((x, y)))
                    {
                        nodes[(x, y)].Print();
                    }
                    else
                    {
                        Console.Write(' ');
                    }
                }
                Console.WriteLine();
            }
        }
    }
}