using Lab1._3;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab1._3.Tests
{
    [TestClass()]
    public class LogicTests
    {
        [TestMethod()]
        public void GetLetterPercentage_MixedRussianText()
        {
            string sentence = "Привет, мир!";
            string result = Logic.GetLetterPercentage(sentence);
            Assert.AreEqual("Всего символов: 12\nБукв: 9\nДоля букв: 75.00%", result);
        }

        [TestMethod()]
        public void GetLetterPercentage_MixedEnglishWithDigits()
        {
            string sentence = "Hello123World";
            string result = Logic.GetLetterPercentage(sentence);
            Assert.AreEqual("Всего символов: 13\nБукв: 10\nДоля букв: 76.92%", result);
        }

        [TestMethod()]
        public void GetLetterPercentage_OnlySpecialCharacters()
        {
            string sentence = "!@#$%^&*()";
            string result = Logic.GetLetterPercentage(sentence);
            Assert.AreEqual("Всего символов: 10\nБукв: 0\nДоля букв: 0.00%", result);
        }

        [TestMethod()]
        public void GetLetterPercentage_EmptyString()
        {
            string sentence = "";
            string result = Logic.GetLetterPercentage(sentence);
            Assert.AreEqual("Предложение пустое", result);
        }

        [TestMethod()]
        public void GetLetterPercentage_OnlyLetters()
        {
            string sentence = "Приветмир";
            string result = Logic.GetLetterPercentage(sentence);
            Assert.AreEqual("Всего символов: 9\nБукв: 9\nДоля букв: 100.00%", result);
        }

        [TestMethod()]
        public void GetLetterPercentage_OnlyDigits()
        {
            string sentence = "1234567890";
            string result = Logic.GetLetterPercentage(sentence);
            Assert.AreEqual("Всего символов: 10\nБукв: 0\nДоля букв: 0.00%", result);
        }

        [TestMethod()]
        public void GetLetterPercentage_LettersAndSymbols()
        {
            string sentence = "Asda12.!";
            string result = Logic.GetLetterPercentage(sentence);
            Assert.AreEqual("Всего символов: 8\nБукв: 4\nДоля букв: 50.00%", result);
        }

        [TestMethod()]
        public void GetLetterPercentage_StringWithSpaces()
        {
            string sentence = "a b c d";
            string result = Logic.GetLetterPercentage(sentence);
            Assert.AreEqual("Всего символов: 7\nБукв: 4\nДоля букв: 57.14%", result);
        }

        [TestMethod()]
        public void GetLetterPercentage_SingleLetter()
        {
            string sentence = "a";
            string result = Logic.GetLetterPercentage(sentence);
            Assert.AreEqual("Всего символов: 1\nБукв: 1\nДоля букв: 100.00%", result);
        }

        [TestMethod()]
        public void GetLetterPercentage_SingleSymbol()
        {
            string sentence = "?";
            string result = Logic.GetLetterPercentage(sentence);
            Assert.AreEqual("Всего символов: 1\nБукв: 0\nДоля букв: 0.00%", result);
        }

        [TestMethod()]
        public void GetLetterPercentage_StringWithNewLine()
        {
            string sentence = "Привет\nмир";
            string result = Logic.GetLetterPercentage(sentence);
            Assert.AreEqual("Всего символов: 10\nБукв: 9\nДоля букв: 90.00%", result);
        }
    }
}