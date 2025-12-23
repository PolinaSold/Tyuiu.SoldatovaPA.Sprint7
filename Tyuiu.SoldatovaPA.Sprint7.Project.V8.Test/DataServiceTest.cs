using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;

namespace Tyuiu.SoldatovaPA.Sprint7.Project.V8.Test
{
    [TestClass]
    public class DataServiceTest_SPA
    {
        [TestMethod]
        public void TestLoadData_SPA()
        {
            var service = new DataService_SPA();
            service.LoadTestData();

            var cars = service.GetCars();
            var drivers = service.GetDrivers();

            Assert.IsTrue(cars.Count > 0);
            Assert.IsTrue(drivers.Count > 0);
        }

        [TestMethod]
        public void TestSortCars_SPA()
        {
            var service = new DataService_SPA();
            service.LoadTestData();

            var sortedByBrand = service.SortCarsByBrand(true);
            Assert.AreEqual("ГАЗель", sortedByBrand[0].Марка);

            var sortedBySpeed = service.SortCarsBySpeed(false);
            Assert.AreEqual(90, sortedBySpeed[0].Скорость);
        }

        [TestMethod]
        public void TestFilterCars_SPA()
        {
            var service = new DataService_SPA();
            service.LoadTestData();

            var filtered = service.FilterCarsByBrand("КАМАЗ");
            Assert.AreEqual(2, filtered.Count);

            filtered = service.FilterCarsByCondition("Хорошее");
            Assert.AreEqual(1, filtered.Count);
        }

        [TestMethod]
        public void TestAddRemoveCar_SPA()
        {
            var service = new DataService_SPA();

            int initialCount = service.GetCars().Count;

            service.AddCar(new CarData_SPA
            {
                Номер = "Т999ТТ77",
                Марка = "Тестовая"
            });

            Assert.AreEqual(initialCount + 1, service.GetCars().Count);
        }

        [TestMethod]
        public void TestStatistics_SPA()
        {
            var service = new DataService_SPA();
            service.LoadTestData();

            var stats = service.GetStatistics();

            Assert.IsTrue(stats.ContainsKey("Машин всего"));
            Assert.IsTrue(stats.ContainsKey("Средняя скорость"));
        }

        [TestMethod]
        public void TestChartData_SPA()
        {
            var service = new DataService_SPA();
            service.LoadTestData();

            var chartData = service.GetChartData();
            Assert.IsTrue(chartData.Count > 0);
        }
    }
}