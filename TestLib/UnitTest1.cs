namespace TestLib
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Shouldly;

    [TestClass]
    public class UnitTest1
    {
        private int j;

        [ClassInitialize]
        public static void ClassInitialise(TestContext testContext)
        { }

        [ClassCleanup]
        public static void ClassCleanup()
        { }

        [TestInitialize]
        public void TestInitialise()
        {
            j = 9;
        }

        [TestCleanup]
        public void TestCleanup()
        { }

        [TestMethod]
        public void PlaceholderTest()
        {
            int i = 3;
            i.ShouldBe(3);
            this.j.ShouldBe(9);
        }
    }
}
