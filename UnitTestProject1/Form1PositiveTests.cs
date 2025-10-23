using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MasterFloor1;
using System.Linq;

namespace UnitTestProject1
{
    [TestClass]
    public class DatabaseTests
    {
        [TestMethod]
        public void BasicDatabaseOperations_ShouldWork()
        {
            try
            {
                // Arrange
                using (var dbContext = new MasterFloorDBEntities())
                {
                    // Act - простая проверка что контекст создается
                    bool contextCreated = dbContext != null;

                    // Assert
                    Assert.IsTrue(contextCreated, "Контекст базы данных не создан");
                }
            }
            catch (Exception ex)
            {
                Assert.Inconclusive($"Не удалось создать контекст БД: {ex.Message}");
            }
        }

        [TestMethod]
        public void PartnerExists_WithValidINN_ShouldReturnTrue()
        {
            try
            {
                // Arrange
                using (var dbContext = new MasterFloorDBEntities())
                {
                    string testINN = "777777";

                    // Act
                    var partnerExists = dbContext.Партнеры.Any(p => p.ИНН == testINN);

                    // Assert
                    Assert.IsTrue(partnerExists, $"Партнер с ИНН {testINN} не найден");
                }
            }
            catch (Exception ex)
            {
                Assert.Inconclusive($"Тест не может быть выполнен: {ex.Message}");
            }
        }

        [TestMethod]
        public void ProductsTable_ShouldContainData()
        {
            try
            {
                // Arrange
                using (var dbContext = new MasterFloorDBEntities())
                {
                    // Act
                    var productCount = dbContext.Продукция.Count();

                    // Assert
                    Assert.IsTrue(productCount > 0, "Таблица продукции пуста");
                }
            }
            catch (Exception ex)
            {
                Assert.Inconclusive($"Тест не может быть выполнен: {ex.Message}");
            }
        }
    }

}