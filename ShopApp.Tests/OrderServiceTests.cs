using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShopApp;
using System;

namespace ShopApp.Tests
{
    [TestClass]
    public class OrderServiceTests
    {
        private OrderService _orderService = null!;

        [TestInitialize]
        public void Setup()
        {
            _orderService = new OrderService();
        }

        #region 1. Корректные сценарии (7 тестов)

        [TestMethod]
        public void CalculateTotal_NoDiscount_ReturnsCorrectTotal()
        {
            // Расчёт заказа без скидки
            decimal result = _orderService.CalculateTotal(100, 2, 0, 200);
            Assert.AreEqual(401, result); // 200 + 200 + 1
        }

        [TestMethod]
        public void CalculateTotal_WithDiscount_ReturnsCorrectTotal()
        {
            // Расчёт заказа со скидкой 10%
            decimal result = _orderService.CalculateTotal(1000, 2, 10, 300);
            Assert.AreEqual(2101, result); // 1800 + 300 + 1
        }

        [TestMethod]
        public void CalculateTotal_ZeroDelivery_ReturnsCorrectTotal()
        {
            // Расчёт заказа с нулевой доставкой
            decimal result = _orderService.CalculateTotal(500, 1, 0, 0);
            Assert.AreEqual(501, result); // 500 + 0 + 1
        }

        [TestMethod]
        public void CalculateTotal_FreeDeliveryWhenTotalAbove5000_ReturnsTotalWithoutDelivery()
        {
            // Расчёт заказа, при котором доставка должна стать бесплатной (сумма > 5000)
            decimal result = _orderService.CalculateTotal(3000, 2, 0, 500);
            Assert.AreEqual(6001, result); // 6000 + 0 + 1 (доставка бесплатно)
        }

        [TestMethod]
        public void CalculateTotal_QuantityEqualsOne_ReturnsCorrectTotal()
        {
            // Расчёт заказа при количестве товара = 1
            decimal result = _orderService.CalculateTotal(1500, 1, 0, 250);
            Assert.AreEqual(1751, result); // 1500 + 250 + 1
        }

        [TestMethod]
        public void CalculateTotal_DiscountZeroPercent_ReturnsCorrectTotal()
        {
            // Расчёт заказа при скидке 0%
            decimal result = _orderService.CalculateTotal(800, 3, 0, 100);
            Assert.AreEqual(2501, result); // 2400 + 100 + 1
        }

        [TestMethod]
        public void CalculateTotal_DiscountOneHundredPercent_ReturnsZeroForProducts()
        {
            // Расчёт заказа при скидке 100%
            decimal result = _orderService.CalculateTotal(500, 5, 100, 300);
            Assert.AreEqual(301, result); // 0 + 300 + 1
        }

        #endregion

        #region 2. Граничные значения (6 тестов)

        [TestMethod]
        public void CalculateTotal_PriceZero_ReturnsTotalWithDelivery()
        {
            // Цена товара равна 0
            decimal result = _orderService.CalculateTotal(0, 10, 0, 200);
            Assert.AreEqual(201, result); // 0 + 200 + 1
        }

        [TestMethod]
        public void CalculateTotal_QuantityZero_ReturnsTotalWithDelivery()
        {
            // Количество товара равно 0
            decimal result = _orderService.CalculateTotal(100, 0, 0, 150);
            Assert.AreEqual(151, result); // 0 + 150 + 1
        }

        [TestMethod]
        public void CalculateTotal_DiscountZero_Boundary_ReturnsCorrectTotal()
        {
            // Скидка равна 0 (граничное значение)
            decimal result = _orderService.CalculateTotal(1000, 1, 0, 100);
            Assert.AreEqual(1101, result);
        }

        [TestMethod]
        public void CalculateTotal_DiscountOneHundred_Boundary_ReturnsCorrectTotal()
        {
            // Скидка равна 100 (граничное значение)
            decimal result = _orderService.CalculateTotal(1000, 1, 100, 100);
            Assert.AreEqual(101, result); // 0 + 100 + 1
        }

        [TestMethod]
        public void CalculateTotal_TotalExactlyFiveThousand_DeliveryNotFree()
        {
            // Итоговая сумма ровно 5000 (доставка НЕ бесплатная)
            decimal result = _orderService.CalculateTotal(2500, 2, 0, 300);
            Assert.AreEqual(5301, result); // 5000 + 300 + 1
        }

        [TestMethod]
        public void CalculateTotal_TotalMoreThanFiveThousand_DeliveryFree()
        {
            // Итоговая сумма больше 5000 (доставка бесплатная)
            decimal result = _orderService.CalculateTotal(2500, 3, 0, 300);
            Assert.AreEqual(7501, result); // 7500 + 0 + 1
        }

        #endregion

        #region 3. Ошибочные ситуации (5 тестов)

        [TestMethod]
        public void CalculateTotal_NegativeProductPrice_ThrowsArgumentException()
        {
            // Отрицательная цена товара
            bool exceptionThrown = false;
            try
            {
                _orderService.CalculateTotal(-100, 2, 0, 200);
            }
            catch (ArgumentException)
            {
                exceptionThrown = true;
            }
            Assert.IsTrue(exceptionThrown, "Должно быть исключение при отрицательной цене");
        }

        [TestMethod]
        public void CalculateTotal_NegativeQuantity_ThrowsArgumentException()
        {
            // Отрицательное количество
            bool exceptionThrown = false;
            try
            {
                _orderService.CalculateTotal(100, -2, 0, 200);
            }
            catch (ArgumentException)
            {
                exceptionThrown = true;
            }
            Assert.IsTrue(exceptionThrown, "Должно быть исключение при отрицательном количестве");
        }

        [TestMethod]
        public void CalculateTotal_NegativeDiscount_ThrowsArgumentException()
        {
            // Отрицательная скидка
            bool exceptionThrown = false;
            try
            {
                _orderService.CalculateTotal(100, 2, -10, 200);
            }
            catch (ArgumentException)
            {
                exceptionThrown = true;
            }
            Assert.IsTrue(exceptionThrown, "Должно быть исключение при отрицательной скидке");
        }

        [TestMethod]
        public void CalculateTotal_DiscountMoreThan100_ThrowsArgumentException()
        {
            // Скидка больше 100%
            bool exceptionThrown = false;
            try
            {
                _orderService.CalculateTotal(100, 2, 150, 200);
            }
            catch (ArgumentException)
            {
                exceptionThrown = true;
            }
            Assert.IsTrue(exceptionThrown, "Должно быть исключение при скидке больше 100%");
        }

        [TestMethod]
        public void CalculateTotal_NegativeDeliveryPrice_ThrowsArgumentException()
        {
            // Отрицательная стоимость доставки
            bool exceptionThrown = false;
            try
            {
                _orderService.CalculateTotal(100, 2, 0, -200);
            }
            catch (ArgumentException)
            {
                exceptionThrown = true;
            }
            Assert.IsTrue(exceptionThrown, "Должно быть исключение при отрицательной стоимости доставки");
        }

        #endregion
    }
}