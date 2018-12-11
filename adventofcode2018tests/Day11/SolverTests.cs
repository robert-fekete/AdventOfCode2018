using adventofcode2018.Day11;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace adventofcode2018tests.Day11
{
    [ExcludeFromCodeCoverage]
    [TestClass]
    public class SolverTests
    {
        [TestMethod]
        public void TestFirstExample()
        {
            var input = @"18";

            var solver = new Solver();
            var result = solver.First(input);

            Assert.AreEqual("33,45", result);
        }

        [TestMethod]
        public void TestFirstInput()
        {
            var input = "6878";

            var solver = new Solver();
            var result = solver.First(input);

            Assert.AreEqual("20,34", result);
        }
    }
}
