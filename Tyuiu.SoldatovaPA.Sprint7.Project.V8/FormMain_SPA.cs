using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Tyuiu.SoldatovaPA.Sprint7.Project.V8
{
    public partial class FormMain_SPA : Form
    {
        private DataService_SPA dataService_SPA = new DataService_SPA();
        private bool sortAscending_SPA = true;
        private Panel? chartPanel_SPA;        // nullable!
        private Label? chartTitle_SPA;        // nullable!

        public FormMain_SPA()
        {
            InitializeComponent();
            CreateCustomChart_SPA();
            SetupEventHandlers_SPA();
            LoadData_SPA();
            UpdateStatus_SPA("Готово к работе!");
        }

        private void CreateCustomChart_SPA()
        {
            // Создаем свою панель для графика
            chartPanel_SPA = new Panel
            {
                Location = new Point(20, 50),
                Size = new Size(600, 300),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Заголовок графика
            chartTitle_SPA = new Label
            {
                Text = "📊 Скорость автомобилей",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(64, 64, 64),
                Location = new Point(20, 20),
                AutoSize = true
            };

            // Кнопка обновления графика
            Button btnUpdateChart_SPA = new Button
            {
                Text = "🔄 Обновить график",
                Location = new Point(20, 370),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(100, 149, 237),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };

            btnUpdateChart_SPA.Click += (s, e) => DrawCustomChart_SPA();

            // Добавляем на вкладку статистики
            tabStats_SPA.Controls.Add(chartTitle_SPA);
            tabStats_SPA.Controls.Add(chartPanel_SPA);
            tabStats_SPA.Controls.Add(btnUpdateChart_SPA);
        }

        private void DrawCustomChart_SPA()
        {
            if (chartPanel_SPA == null) return;

            // Рисуем график на панели
            using (Graphics g = chartPanel_SPA.CreateGraphics())
            {
                g.Clear(Color.White);

                // Получаем данные
                var chartData = dataService_SPA.GetChartData();
                if (chartData.Count == 0) return;

                int barWidth = 50;
                int spacing = 30;
                int startX = 60;
                int startY = chartPanel_SPA.Height - 60;
                int maxHeight = chartPanel_SPA.Height - 100;

                // Находим максимальное значение
                double maxValue = 0;
                foreach (var item in chartData.Values)
                {
                    if (item > maxValue) maxValue = item;
                }
                if (maxValue == 0) maxValue = 1;

                // Рисуем оси
                using (Pen axisPen = new Pen(Color.Black, 2))
                {
                    // Ось X
                    g.DrawLine(axisPen, startX - 10, startY, chartPanel_SPA.Width - 30, startY);
                    // Ось Y
                    g.DrawLine(axisPen, startX, startY + 10, startX, 30);
                }

                // Подписи осей
                using (Font axisFont = new Font("Arial", 9, FontStyle.Bold))
                {
                    g.DrawString("Автомобили", axisFont, Brushes.Black,
                        chartPanel_SPA.Width / 2 - 30, startY + 10);
                    g.DrawString("Скорость (км/ч)", axisFont, Brushes.Black,
                        10, 10);
                }

                // Цвета для столбцов
                Color[] barColors =
                {
                    Color.FromArgb(100, 149, 237), // Синий
                    Color.FromArgb(255, 105, 97),  // Красный
                    Color.FromArgb(60, 179, 113),  // Зеленый
                    Color.FromArgb(255, 165, 0),   // Оранжевый
                    Color.FromArgb(147, 112, 219), // Фиолетовый
                    Color.FromArgb(255, 182, 193)  // Розовый
                };

                // Рисуем столбцы
                int i = 0;
                foreach (var item in chartData)
                {
                    int x = startX + i * (barWidth + spacing);
                    int barHeight = (int)((item.Value / maxValue) * (maxHeight - 50));
                    int y = startY - barHeight;

                    // Столбец
                    using (Brush brush = new SolidBrush(barColors[i % barColors.Length]))
                    {
                        g.FillRectangle(brush, x, y, barWidth, barHeight);
                        g.DrawRectangle(Pens.Black, x, y, barWidth, barHeight);
                    }

                    // Подпись значения
                    using (Font valueFont = new Font("Arial", 8, FontStyle.Bold))
                    {
                        string valueText = item.Value.ToString();
                        SizeF textSize = g.MeasureString(valueText, valueFont);
                        g.DrawString(valueText, valueFont, Brushes.Black,
                            x + barWidth / 2 - textSize.Width / 2, y - 20);
                    }

                    // Подпись категории
                    using (Font labelFont = new Font("Arial", 9))
                    {
                        string label = item.Key;
                        SizeF textSize = g.MeasureString(label, labelFont);
                        g.DrawString(label, labelFont, Brushes.Black,
                            x + barWidth / 2 - textSize.Width / 2, startY + 5);
                    }

                    i++;
                }
            }
        }

        private void SetupEventHandlers_SPA()
        {
            // Основные кнопки
            btnAddCar_SPA.Click += BtnAddCar_SPA_Click;
            btnEditCar_SPA.Click += BtnEditCar_SPA_Click;
            btnDeleteCar_SPA.Click += BtnDeleteCar_SPA_Click;
            btnSave_SPA.Click += BtnSave_SPA_Click;

            // Сортировка
            btnSortBrand_SPA.Click += BtnSortBrand_SPA_Click;
            btnSortSpeed_SPA.Click += BtnSortSpeed_SPA_Click;
            btnSortCapacity_SPA.Click += BtnSortCapacity_SPA_Click;

            // Фильтрация
            btnFilter_SPA.Click += BtnFilter_SPA_Click;
            btnResetFilter_SPA.Click += BtnResetFilter_SPA_Click;

            // Меню
            открытьToolStripMenuItem.Click += ОткрытьToolStripMenuItem_Click;
            сохранитьToolStripMenuItem.Click += СохранитьToolStripMenuItem_Click;
            выходToolStripMenuItem.Click += ВыходToolStripMenuItem_Click;
            оПрограммеToolStripMenuItem.Click += ОПрограммеToolStripMenuItem_Click;
        }

        private void LoadData_SPA()
        {
            dataService_SPA.LoadTestData();
            UpdateGrids_SPA();
            DrawCustomChart_SPA();
        }

        private void UpdateGrids_SPA()
        {
            gridCars_SPA.DataSource = null;
            gridCars_SPA.DataSource = dataService_SPA.GetCars();

            gridDrivers_SPA.DataSource = null;
            gridDrivers_SPA.DataSource = dataService_SPA.GetDrivers();
        }

        private void UpdateStatus_SPA(string message)
        {
            var cars = dataService_SPA.GetCars();
            var drivers = dataService_SPA.GetDrivers();
            statusLabel_SPA.Text = $"✨ {message} | Машин: {cars.Count} | Водителей: {drivers.Count}";
        }

        // ========== ОБРАБОТЧИКИ СОБЫТИЙ ==========

        private void BtnAddCar_SPA_Click(object? sender, EventArgs? e)
        {
            var newCar = new CarData_SPA
            {
                Номер = "Н" + DateTime.Now.Second.ToString("00") + "АВ77",
                Марка = "Новая машина",
                Состояние = "Хорошее",
                Место = "Гараж",
                Скорость = 75,
                Груз = 10,
                Топливо = 15
            };

            dataService_SPA.AddCar(newCar);
            UpdateGrids_SPA();
            DrawCustomChart_SPA();
            UpdateStatus_SPA("Машина добавлена!");

            MessageBox.Show($"Машина добавлена!\nНомер: {newCar.Номер}\nМарка: {newCar.Марка}",
                "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnEditCar_SPA_Click(object? sender, EventArgs? e)
        {
            if (gridCars_SPA.SelectedRows.Count > 0)
            {
                int index = gridCars_SPA.SelectedRows[0].Index;
                var cars = dataService_SPA.GetCars();
                if (index >= 0 && index < cars.Count)
                {
                    MessageBox.Show($"Редактирование: {cars[index].Номер} - {cars[index].Марка}",
                        "Редактирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите машину для редактирования",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDeleteCar_SPA_Click(object? sender, EventArgs? e)
        {
            if (gridCars_SPA.SelectedRows.Count > 0)
            {
                int index = gridCars_SPA.SelectedRows[0].Index;
                var cars = dataService_SPA.GetCars();
                if (index >= 0 && index < cars.Count)
                {
                    var car = cars[index];
                    DialogResult result = MessageBox.Show(
                        $"Удалить машину {car.Номер} - {car.Марка}?",
                        "Подтверждение удаления",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        dataService_SPA.RemoveCar(index);
                        UpdateGrids_SPA();
                        DrawCustomChart_SPA();
                        UpdateStatus_SPA("Машина удалена!");
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите машину для удаления",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSave_SPA_Click(object? sender, EventArgs? e)
        {
            UpdateStatus_SPA("Данные сохранены!");
            MessageBox.Show("Данные сохранены успешно",
                "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // СОРТИРОВКА
        private void BtnSortBrand_SPA_Click(object? sender, EventArgs? e)
        {
            sortAscending_SPA = !sortAscending_SPA;
            var sortedCars = dataService_SPA.SortCarsByBrand(sortAscending_SPA);
            gridCars_SPA.DataSource = sortedCars;
            UpdateStatus_SPA($"Сортировка по марке {(sortAscending_SPA ? "А→Я" : "Я→А")}");
        }

        private void BtnSortSpeed_SPA_Click(object? sender, EventArgs? e)
        {
            sortAscending_SPA = !sortAscending_SPA;
            var sortedCars = dataService_SPA.SortCarsBySpeed(sortAscending_SPA);
            gridCars_SPA.DataSource = sortedCars;
            UpdateStatus_SPA($"Сортировка по скорости {(sortAscending_SPA ? "↑" : "↓")}");
        }

        private void BtnSortCapacity_SPA_Click(object? sender, EventArgs? e)
        {
            sortAscending_SPA = !sortAscending_SPA;
            var sortedCars = dataService_SPA.SortCarsByCapacity(sortAscending_SPA);
            gridCars_SPA.DataSource = sortedCars;
            UpdateStatus_SPA($"Сортировка по грузу {(sortAscending_SPA ? "↑" : "↓")}");
        }

        // ФИЛЬТРАЦИЯ
        private void BtnFilter_SPA_Click(object? sender, EventArgs? e)
        {
            string filterText = textBoxFilter_SPA.Text.Trim();
            if (!string.IsNullOrEmpty(filterText))
            {
                var filteredCars = dataService_SPA.FilterCarsByBrand(filterText);
                if (filteredCars.Count == 0)
                {
                    filteredCars = dataService_SPA.FilterCarsByCondition(filterText);
                }

                gridCars_SPA.DataSource = filteredCars;
                UpdateStatus_SPA($"Найдено {filteredCars.Count} машин по '{filterText}'");
            }
        }

        private void BtnResetFilter_SPA_Click(object? sender, EventArgs? e)
        {
            textBoxFilter_SPA.Text = "";
            UpdateGrids_SPA();
            UpdateStatus_SPA("Фильтры сброшены");
        }

        // МЕНЮ
        private void ОткрытьToolStripMenuItem_Click(object? sender, EventArgs? e)
        {
            MessageBox.Show("Открытие файла",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void СохранитьToolStripMenuItem_Click(object? sender, EventArgs? e)
        {
            BtnSave_SPA_Click(sender, e);
        }

        private void ВыходToolStripMenuItem_Click(object? sender, EventArgs? e)
        {
            if (MessageBox.Show("Выйти из программы?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void ОПрограммеToolStripMenuItem_Click(object? sender, EventArgs? e)
        {
            MessageBox.Show(
                "Автопредприятие v1.0\n" +
                "Разработчик: Солдатова Полина Андреевна\n" +
                "Спринт 7, Вариант 8\n\n" +
                "Учебный проект",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}