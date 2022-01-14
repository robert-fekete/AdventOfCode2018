using adventofcode2018.Day25;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;

namespace adventofcode2018tests.Day25
{
    [ExcludeFromCodeCoverage]
    [TestClass]
    public class SolverTests
    {
        [TestMethod]
        public void TestFirstExample()
        {
            var input = @"0,0,0,0
                          3,0,0,0
                          0,3,0,0
                          0,0,3,0
                          0,0,0,3
                          0,0,0,6
                          9,0,0,0
                         12,0,0,0".Split('\n').Select(l => l.Trim());

            var solver = new Solver();
            var result = solver.First(input);

            Assert.AreEqual(2, result);
        }

        [TestMethod]
        public void TestFirstExample1()
        {
            var input = @"-1,2,2,0
                          0,0,2,-2
                          0,0,0,-2
                          -1,2,0,0
                          -2,-2,-2,2
                          3,0,2,-1
                          -1,3,2,2
                          -1,0,-1,0
                          0,2,1,-2
                          3,0,0,0".Split('\n').Select(l => l.Trim());

            var solver = new Solver();
            var result = solver.First(input);

            Assert.AreEqual(4, result);
        }

        [TestMethod]
        public void TestFirstExample2()
        {
            var input = @"1,-1,0,1
                          2,0,-1,0
                          3,2,-1,0
                          0,0,3,1
                          0,0,-1,-1
                          2,3,-2,0
                          -2,2,0,0
                          2,-2,0,-1
                          1,-1,0,-1
                          3,2,0,2".Split('\n').Select(l => l.Trim());

            var solver = new Solver();
            var result = solver.First(input);

            Assert.AreEqual(3, result);
        }
        [TestMethod]
        public void TestFirstExample3()
        {
            var input = @"1,-1,-1,-2
                          -2,-2,0,1
                          0,2,1,3
                          -2,3,-2,1
                          0,2,3,-2
                          -1,-1,1,-2
                          0,-2,-1,0
                          -2,2,3,-1
                          1,2,2,0
                          -1,-2,0,-2".Split('\n').Select(l => l.Trim());

            var solver = new Solver();
            var result = solver.First(input);

            Assert.AreEqual(8, result);
        }

        [TestMethod]
        [DeploymentItem("Day25\\input.txt", "Day25")]
        public void TestFirstInput()
        {
            var input = File.ReadAllLines("Day25\\input.txt");

            var solver = new Solver();
            var result = solver.First(input);

            Assert.AreEqual(-1, result);
        }

        [TestMethod]
        public void TestSecondExample()
        {
            var input = @"Immune System:
                          17 units each with 5390 hit points (weak to radiation, bludgeoning) with an attack that does 4507 fire damage at initiative 2
                          989 units each with 1274 hit points (immune to fire; weak to bludgeoning, slashing) with an attack that does 25 slashing damage at initiative 3
                          
                          Infection:
                          801 units each with 4706 hit points (weak to radiation) with an attack that does 116 bludgeoning damage at initiative 1
                          4485 units each with 2961 hit points (immune to radiation; weak to fire, cold) with an attack that does 12 slashing damage at initiative 4".Split('\n').Select(l => l.Trim());

            var solver = new Solver();
            var result = solver.Second(input);

            Assert.AreEqual(51, result);
        }

        [TestMethod]
        [DeploymentItem("Day25\\input.txt", "Day25")]
        public void TestSecondInput()
        {
            var input = File.ReadAllLines("Day25\\input.txt");

            var solver = new Solver();
            var result = solver.Second(input);

            Assert.AreEqual(4573, result);
        }
    }
}
