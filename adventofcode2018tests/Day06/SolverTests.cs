using adventofcode2018.Day06;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;

namespace adventofcode2018tests.Day06
{
    [ExcludeFromCodeCoverage]
    [TestClass]
    public class SolverTests
    {
        [TestMethod]
        [DeploymentItem("Day06\\input.txt", "Day06")]
        public void GenerateImages()
        {
            var coordinates = File.ReadAllLines("Day06\\input.txt").
                                Select(line => line.Trim()).
                                Select(line => line.Split(',').
                                    Select(p => p.Trim()).
                                    Select(p => int.Parse(p))).
                                Select(parts => (parts.First(), parts.Skip(1).First()));
            var generator = new ImageGenerator(coordinates);
            generator.SaveImage(@"C:\Users\Roberto\source\repos\adventofcode2018\adventofcode2018\06_big.png", 10);
            generator.SaveImage(@"C:\Users\Roberto\source\repos\adventofcode2018\adventofcode2018\06_big2.png", 150);

            var coordinatesSmall = @"1, 1
                                1, 6
                                8, 3
                                3, 4
                                5, 5
                                8, 9".Split('\n').
                                Select(line => line.Trim()).
                                Select(line => line.Split(',').
                                    Select(p => p.Trim()).
                                    Select(p => int.Parse(p))).
                                Select(parts => (parts.First(), parts.Skip(1).First()));
            var generatorSmall = new ImageGenerator(coordinatesSmall);
            generatorSmall.SaveImage(@"C:\Users\Roberto\source\repos\adventofcode2018\adventofcode2018\06_small.png", 1);
            generatorSmall.SaveImage(@"C:\Users\Roberto\source\repos\adventofcode2018\adventofcode2018\06_small2.png", 10);
        }
    }
}
