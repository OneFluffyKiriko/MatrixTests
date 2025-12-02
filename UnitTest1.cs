using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Reflection;
using Lab2csharp; // або простір імен твого проєкту

namespace Lab2Tests
{
    [TestClass]
    public class IntArrayProcessorTests
    {
        // Допоміжний метод для встановлення приватного поля arr
        private void SetArray(IntArrayProcessor processor, int[] data)
        {
            FieldInfo field = typeof(IntArrayProcessor)
                .GetField("arr", BindingFlags.NonPublic | BindingFlags.Instance);

            field.SetValue(processor, data);
        }

        [TestMethod]
        public void Test_GetMaxAbsolute()
        {
            // Створюємо об'єкт на 5 елементів
            IntArrayProcessor processor = new IntArrayProcessor(5);

            // Вхідні дані
            int[] input = { -5, 3, 0, -10, 4 };

            // Передаємо масив у приватне поле
            SetArray(processor, input);

            // Очікуваний результат
            int expected = -10; // метод повертає сам елемент, не модуль

            // Виклик
            int actual = processor.GetMaxAbsolute();

            // Перевірка
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Test_SumAfterLastZero()
        {
            IntArrayProcessor processor = new IntArrayProcessor(7);

            int[] input = { 4, 0, 3, -2, 0, 5, 1 };
            SetArray(processor, input);

            // Останній нуль на index=4 → сума: 5 + 1 = 6
            int expected = 6;

            int actual = processor.SumAfterLastZero();

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Test_SumAfterLastZero_NoZero()
        {
            IntArrayProcessor processor = new IntArrayProcessor(4);

            int[] input = { 1, 2, 3, 4 };
            SetArray(processor, input);

            int expected = 0;

            int actual = processor.SumAfterLastZero();

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Test_SumAfterLastZero_ZeroAtEnd()
        {
            IntArrayProcessor processor = new IntArrayProcessor(5);

            int[] input = { 1, 2, 3, 4, 0 }; 
            SetArray(processor, input);

            int expected = 0; // після останнього нуля немає елементів

            int actual = processor.SumAfterLastZero();

            Assert.AreEqual(expected, actual);
        }
    }
}