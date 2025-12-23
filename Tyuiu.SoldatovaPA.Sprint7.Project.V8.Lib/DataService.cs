using System;
using System.Collections.Generic;
using System.Linq;

namespace Tyuiu.SoldatovaPA.Sprint7.Project.V8
{
    public class CarData_SPA
    {
        public string Номер { get; set; }
        public string Марка { get; set; }
        public string Состояние { get; set; }
        public string Место { get; set; }
        public double Скорость { get; set; }
        public double Груз { get; set; }
        public double Топливо { get; set; }

        public CarData_SPA()
        {
            Номер = "";
            Марка = "";
            Состояние = "";
            Место = "";
            Скорость = 0;
            Груз = 0;
            Топливо = 0;
        }
    }

    public class DriverData_SPA
    {
        public int Номер { get; set; }
        public string Фамилия { get; set; }
        public string Имя { get; set; }
        public string Отчество { get; set; }
        public DateTime Рождение { get; set; }
        public int Стаж { get; set; }
        public decimal Зарплата { get; set; }

        public DriverData_SPA()
        {
            Фамилия = "";
            Имя = "";
            Отчество = "";
            Рождение = DateTime.Now;
            Стаж = 0;
            Зарплата = 0;
        }
    }

    public class DataService_SPA
    {
        private List<CarData_SPA> cars = new List<CarData_SPA>();
        private List<DriverData_SPA> drivers = new List<DriverData_SPA>();

        public void LoadTestData()
        {
            cars.Clear();
            drivers.Clear();

            cars.Add(new CarData_SPA { Номер = "А123ВС77", Марка = "КАМАЗ", Состояние = "Хорошее", Место = "Гараж", Скорость = 70, Груз = 15, Топливо = 25 });
            cars.Add(new CarData_SPA { Номер = "В456ОР78", Марка = "ГАЗель", Состояние = "Отличное", Место = "Парковка", Скорость = 80, Груз = 5, Топливо = 12 });
            cars.Add(new CarData_SPA { Номер = "С789ТУ99", Марка = "Лада", Состояние = "Нормальное", Место = "Улица", Скорость = 90, Груз = 0, Топливо = 8 });
            cars.Add(new CarData_SPA { Номер = "Е321КХ77", Марка = "КАМАЗ", Состояние = "Ремонт", Место = "Сервис", Скорость = 60, Груз = 20, Топливо = 30 });

            drivers.Add(new DriverData_SPA { Номер = 101, Фамилия = "Иванов", Имя = "Иван", Отчество = "Иванович", Рождение = new DateTime(1985, 5, 15), Стаж = 10, Зарплата = 45000 });
            drivers.Add(new DriverData_SPA { Номер = 102, Фамилия = "Петрова", Имя = "Анна", Отчество = "Сергеевна", Рождение = new DateTime(1990, 8, 22), Стаж = 7, Зарплата = 42000 });
            drivers.Add(new DriverData_SPA { Номер = 103, Фамилия = "Сидоров", Имя = "Алексей", Отчество = "Петрович", Рождение = new DateTime(1978, 3, 10), Стаж = 15, Зарплата = 50000 });
        }

        public List<CarData_SPA> GetCars() => cars ?? new List<CarData_SPA>();
        public List<DriverData_SPA> GetDrivers() => drivers ?? new List<DriverData_SPA>();

        public void AddCar(CarData_SPA car)
        {
            if (car != null)
                cars.Add(car);
        }

        public void RemoveCar(int index)
        {
            if (index >= 0 && index < cars.Count)
                cars.RemoveAt(index);
        }

        // СОРТИРОВКА
        public List<CarData_SPA> SortCarsByBrand(bool ascending = true)
        {
            return ascending
                ? cars.OrderBy(c => c?.Марка ?? "").ToList()
                : cars.OrderByDescending(c => c?.Марка ?? "").ToList();
        }

        public List<CarData_SPA> SortCarsBySpeed(bool ascending = true)
        {
            return ascending
                ? cars.OrderBy(c => c?.Скорость ?? 0).ToList()
                : cars.OrderByDescending(c => c?.Скорость ?? 0).ToList();
        }

        public List<CarData_SPA> SortCarsByCapacity(bool ascending = true)
        {
            return ascending
                ? cars.OrderBy(c => c?.Груз ?? 0).ToList()
                : cars.OrderByDescending(c => c?.Груз ?? 0).ToList();
        }

        // ФИЛЬТРАЦИЯ
        public List<CarData_SPA> FilterCarsByBrand(string brand)
        {
            if (string.IsNullOrEmpty(brand))
                return GetCars();

            return cars.Where(c => c?.Марка?.Contains(brand, StringComparison.OrdinalIgnoreCase) ?? false)
                       .ToList();
        }

        public List<CarData_SPA> FilterCarsByCondition(string condition)
        {
            if (string.IsNullOrEmpty(condition))
                return GetCars();

            return cars.Where(c => c?.Состояние?.Contains(condition, StringComparison.OrdinalIgnoreCase) ?? false)
                       .ToList();
        }

        // СТАТИСТИКА
        public Dictionary<string, object> GetStatistics()
        {
            var stats = new Dictionary<string, object>();

            stats["Машин всего"] = cars?.Count ?? 0;
            stats["Водителей всего"] = drivers?.Count ?? 0;

            if (cars != null && cars.Count > 0)
            {
                stats["Средняя скорость"] = Math.Round(cars.Average(c => c?.Скорость ?? 0), 1);
                stats["Средний груз"] = Math.Round(cars.Average(c => c?.Груз ?? 0), 1);
                stats["Макс скорость"] = cars.Max(c => c?.Скорость ?? 0);
                stats["Мин скорость"] = cars.Min(c => c?.Скорость ?? 0);
                stats["Всего топлива"] = cars.Sum(c => c?.Топливо ?? 0);
            }
            else
            {
                stats["Средняя скорость"] = 0.0;
                stats["Средний груз"] = 0.0;
                stats["Макс скорость"] = 0.0;
                stats["Мин скорость"] = 0.0;
                stats["Всего топлива"] = 0.0;
            }

            if (drivers != null && drivers.Count > 0)
            {
                stats["Средний стаж"] = Math.Round(drivers.Average(d => d?.Стаж ?? 0), 1);
                stats["Средняя зарплата"] = Math.Round(drivers.Average(d => d?.Зарплата ?? 0), 0);
            }
            else
            {
                stats["Средний стаж"] = 0.0;
                stats["Средняя зарплата"] = 0.0;
            }

            return stats;
        }

        // Данные для простого графика (столбчатая диаграмма)
        public Dictionary<string, double> GetChartData()
        {
            try
            {
                return cars?.Where(c => !string.IsNullOrEmpty(c?.Марка))
                           .GroupBy(c => c!.Марка!)
                           .ToDictionary(
                               g => g.Key,
                               g => Math.Round(g.Average(c => c?.Скорость ?? 0), 1)
                           ) ?? new Dictionary<string, double>();
            }
            catch
            {
                return new Dictionary<string, double>();
            }
        }

        // Дополнительный метод: данные для круговой диаграммы (состояние автомобилей)
        public Dictionary<string, int> GetConditionChartData()
        {
            try
            {
                return cars?.Where(c => !string.IsNullOrEmpty(c?.Состояние))
                           .GroupBy(c => c!.Состояние!)
                           .ToDictionary(
                               g => g.Key,
                               g => g.Count()
                           ) ?? new Dictionary<string, int>();
            }
            catch
            {
                return new Dictionary<string, int>();
            }
        }

        // Дополнительный метод: данные для графика грузоподъемности
        public Dictionary<string, double> GetCapacityChartData()
        {
            try
            {
                return cars?.Where(c => !string.IsNullOrEmpty(c?.Марка))
                           .GroupBy(c => c!.Марка!)
                           .ToDictionary(
                               g => g.Key,
                               g => Math.Round(g.Average(c => c?.Груз ?? 0), 1)
                           ) ?? new Dictionary<string, double>();
            }
            catch
            {
                return new Dictionary<string, double>();
            }
        }

        // Метод для поиска автомобиля по номеру
        public CarData_SPA? FindCarByNumber(string number)
        {
            if (string.IsNullOrEmpty(number) || cars == null)
                return null;

            return cars.FirstOrDefault(c =>
                c?.Номер?.Equals(number, StringComparison.OrdinalIgnoreCase) ?? false);
        }

        // Метод для поиска водителя по фамилии
        public List<DriverData_SPA> FindDriverByLastName(string lastName)
        {
            if (string.IsNullOrEmpty(lastName) || drivers == null)
                return new List<DriverData_SPA>();

            return drivers.Where(d =>
                d?.Фамилия?.Contains(lastName, StringComparison.OrdinalIgnoreCase) ?? false)
                .ToList();
        }

        // Метод для расчета общего расхода топлива
        public double CalculateTotalFuelConsumption()
        {
            return cars?.Sum(c => c?.Топливо ?? 0) ?? 0;
        }

        // Метод для получения автомобилей, требующих заправки (топливо < 10)
        public List<CarData_SPA> GetCarsNeedRefueling()
        {
            return cars?.Where(c => (c?.Топливо ?? 0) < 10).ToList()
                   ?? new List<CarData_SPA>();
        }

        // Метод для получения автомобилей с высокой скоростью (> 80 км/ч)
        public List<CarData_SPA> GetHighSpeedCars()
        {
            return cars?.Where(c => (c?.Скорость ?? 0) > 80).ToList()
                   ?? new List<CarData_SPA>();
        }
    }
}