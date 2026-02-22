using kalkulacka;

namespace kalkulackaTest;


    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void Secti()
        {
            var kalkulacka = new Kalkulacka();
            Assert.AreEqual(5, kalkulacka.Secti(3, 2));
            Assert.AreEqual(0, kalkulacka.Secti(-1, 1));
            Assert.AreEqual(-10, kalkulacka.Secti(-3, 2));

    }
    }

