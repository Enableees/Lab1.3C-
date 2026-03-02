using Lab1._3;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab1._3.Tests
{
    [TestClass()]
    public class Tests
    {
        [TestMethod()]
        public void Test1()
        {
            string sentence = "Привет, мир!";

            int result = Logic.CountLetters(sentence);

            Assert.AreEqual(9, result);
        }

        [TestMethod()]
        public void Test2()
        {
            string sentence = "Hello123World";

            int result = Logic.CountLetters(sentence);

            Assert.AreEqual(10, result);
        }

        [TestMethod()]
        public void Test3()
        {
            string sentence = "!@#$%^&*()";

            int result = Logic.CountLetters(sentence);

            Assert.AreEqual(0, result);
        }

        [TestMethod()]
        public void Test4()
        {
            string sentence = "";

            int result = Logic.CountLetters(sentence);

            Assert.AreEqual(0, result);
        }

        [TestMethod()]
        public void Test5()
        {
            string sentence = "Привет, мир!";

            double result = Logic.GetLetterPercentage(sentence, 9);

            Assert.AreEqual(75, result);
        }

        [TestMethod()]
        public void Test6()
        {
            string sentence = "Приветмир";

            double result = Logic.GetLetterPercentage(sentence, 9);

            Assert.AreEqual(100, result);
        }

        [TestMethod()]
        public void Test7()
        {
            string sentence = "1234567890";

            double result = Logic.GetLetterPercentage(sentence, 0);

            Assert.AreEqual(0, result);
        }

        [TestMethod()]
        public void Test8()
        {
            string sentence = "";

            double result = Logic.GetLetterPercentage(sentence, 0);

            Assert.AreEqual(0, result);
        }

        [TestMethod()]
        public void Test9()
        {
            string sentence = "Asdas 2 .!";

            double result = Logic.GetLetterPercentage(sentence, 5);

            Assert.AreEqual(50, result);
        }
    }
}