using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;
using HvorenkovAO_01_01;
namespace test
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        //проверка правильности входных данных
        public void Food_CalculateQ()
        {
            // ввод
            var food = new Food("Тест", 1.111, 2.222);

            // расчет
            double result = food.CalculateQ();
            double expected = 2.222 * 8 + 1.111 * 5; // 17.776 + 5.555 = 23.331

            // сравнение
            Assert.AreEqual(23.33, result, 0.01); // Проверка с точностью до 2 знаков
        }

        [TestMethod]
        //проверка правильности входных данных
        public void FoodWithFats_CalculateQ2()
        {
            // ввод
            var food = new FatFood("Тест", 1.111, 2.222, 3.333);

            // расчет
            double result = food.CalculateQ();
            double baseQ = 2.222 * 8 + 1.111 * 5; // 23.331
            double expected = baseQ * 1.2 + 3.333 * 9; // 27.9972 + 29.997 = 57.9942

            // сравнение
            Assert.AreEqual(57.99, result, 0.01); // Проверка с точностью до 2 знаков
        }
        [TestMethod]
        //проверка на качество без жира
        public void FoodWithFats()
        {
            // ввод
            var food = new FatFood("Обезжиренный продукт", 10, 10, 0);

            // рачсчет
            double result = food.CalculateQ();
            double baseQ = 10 * 8 + 10 * 5; // 130
            double expected = baseQ * 1.2 + 0 * 9; // 156

            // сравнение
            Assert.AreEqual(expected, result, 0.01);
        }
    }
}
