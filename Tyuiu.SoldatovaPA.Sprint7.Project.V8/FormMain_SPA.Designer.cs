namespace Tyuiu.SoldatovaPA.Sprint7.Project.V8
{
    partial class FormMain_SPA
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop_SPA;
        private System.Windows.Forms.Label labelTitle_SPA;
        private System.Windows.Forms.TabControl tabControlMain_SPA;
        private System.Windows.Forms.TabPage tabCars_SPA;
        private System.Windows.Forms.TabPage tabDrivers_SPA;
        private System.Windows.Forms.TabPage tabStats_SPA;
        private System.Windows.Forms.DataGridView gridCars_SPA;
        private System.Windows.Forms.Button btnAddCar_SPA;
        private System.Windows.Forms.Button btnEditCar_SPA;
        private System.Windows.Forms.Button btnDeleteCar_SPA;
        private System.Windows.Forms.Button btnSave_SPA;
        private System.Windows.Forms.MenuStrip menuStrip1_SPA;
        private System.Windows.Forms.ToolStripMenuItem файлToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem открытьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сохранитьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem выходToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem помощьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem оПрограммеToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1_SPA;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel_SPA;
        private System.Windows.Forms.DataGridView gridDrivers_SPA;
        private System.Windows.Forms.Label labelCarsTitle_SPA;
        private System.Windows.Forms.Label labelDriversTitle_SPA;
        private System.Windows.Forms.Button btnSortBrand_SPA;
        private System.Windows.Forms.Button btnSortSpeed_SPA;
        private System.Windows.Forms.Button btnSortCapacity_SPA;
        private System.Windows.Forms.TextBox textBoxFilter_SPA;
        private System.Windows.Forms.Button btnFilter_SPA;
        private System.Windows.Forms.Button btnResetFilter_SPA;
        private System.Windows.Forms.Label labelFilter_SPA;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop_SPA = new System.Windows.Forms.Panel();
            this.labelTitle_SPA = new System.Windows.Forms.Label();
            this.tabControlMain_SPA = new System.Windows.Forms.TabControl();
            this.tabCars_SPA = new System.Windows.Forms.TabPage();
            this.labelFilter_SPA = new System.Windows.Forms.Label();
            this.btnResetFilter_SPA = new System.Windows.Forms.Button();
            this.btnFilter_SPA = new System.Windows.Forms.Button();
            this.textBoxFilter_SPA = new System.Windows.Forms.TextBox();
            this.btnSortCapacity_SPA = new System.Windows.Forms.Button();
            this.btnSortSpeed_SPA = new System.Windows.Forms.Button();
            this.btnSortBrand_SPA = new System.Windows.Forms.Button();
            this.labelCarsTitle_SPA = new System.Windows.Forms.Label();
            this.gridCars_SPA = new System.Windows.Forms.DataGridView();
            this.btnAddCar_SPA = new System.Windows.Forms.Button();
            this.btnEditCar_SPA = new System.Windows.Forms.Button();
            this.btnDeleteCar_SPA = new System.Windows.Forms.Button();
            this.btnSave_SPA = new System.Windows.Forms.Button();
            this.tabDrivers_SPA = new System.Windows.Forms.TabPage();
            this.labelDriversTitle_SPA = new System.Windows.Forms.Label();
            this.gridDrivers_SPA = new System.Windows.Forms.DataGridView();
            this.tabStats_SPA = new System.Windows.Forms.TabPage();
            this.menuStrip1_SPA = new System.Windows.Forms.MenuStrip();
            this.файлToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.открытьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.сохранитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выходToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.помощьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.оПрограммеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1_SPA = new System.Windows.Forms.StatusStrip();
            this.statusLabel_SPA = new System.Windows.Forms.ToolStripStatusLabel();

            // Размещение
            this.panelTop_SPA.SuspendLayout();
            this.tabControlMain_SPA.SuspendLayout();
            this.tabCars_SPA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCars_SPA)).BeginInit();
            this.tabDrivers_SPA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDrivers_SPA)).BeginInit();
            this.tabStats_SPA.SuspendLayout();
            this.menuStrip1_SPA.SuspendLayout();
            this.statusStrip1_SPA.SuspendLayout();
            this.SuspendLayout();

            // Основная форма
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            this.ClientSize = new System.Drawing.Size(1100, 750);
            this.Controls.Add(this.tabControlMain_SPA);
            this.Controls.Add(this.panelTop_SPA);
            this.Controls.Add(this.menuStrip1_SPA);
            this.Controls.Add(this.statusStrip1_SPA);
            this.MainMenuStrip = this.menuStrip1_SPA;
            this.Name = "FormMain_SPA";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Автопредприятие | Солдатова П.А.";

            // Верхняя панель
            this.panelTop_SPA.BackColor = System.Drawing.Color.FromArgb(100, 149, 237);
            this.panelTop_SPA.Controls.Add(this.labelTitle_SPA);
            this.panelTop_SPA.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop_SPA.Location = new System.Drawing.Point(0, 28);
            this.panelTop_SPA.Name = "panelTop_SPA";
            this.panelTop_SPA.Size = new System.Drawing.Size(1100, 80);

            this.labelTitle_SPA.AutoSize = true;
            this.labelTitle_SPA.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.labelTitle_SPA.ForeColor = System.Drawing.Color.White;
            this.labelTitle_SPA.Location = new System.Drawing.Point(20, 20);
            this.labelTitle_SPA.Name = "labelTitle_SPA";
            this.labelTitle_SPA.Size = new System.Drawing.Size(463, 41);
            this.labelTitle_SPA.Text = "🚗 Автопредприятие Солдатовой";

            // Вкладки
            this.tabControlMain_SPA.Controls.Add(this.tabCars_SPA);
            this.tabControlMain_SPA.Controls.Add(this.tabDrivers_SPA);
            this.tabControlMain_SPA.Controls.Add(this.tabStats_SPA);
            this.tabControlMain_SPA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain_SPA.Location = new System.Drawing.Point(0, 108);
            this.tabControlMain_SPA.Name = "tabControlMain_SPA";
            this.tabControlMain_SPA.SelectedIndex = 0;
            this.tabControlMain_SPA.Size = new System.Drawing.Size(1100, 642);

            // Вкладка автомобилей
            this.tabCars_SPA.BackColor = System.Drawing.Color.FromArgb(245, 245, 255);
            this.tabCars_SPA.Controls.Add(this.labelFilter_SPA);
            this.tabCars_SPA.Controls.Add(this.btnResetFilter_SPA);
            this.tabCars_SPA.Controls.Add(this.btnFilter_SPA);
            this.tabCars_SPA.Controls.Add(this.textBoxFilter_SPA);
            this.tabCars_SPA.Controls.Add(this.btnSortCapacity_SPA);
            this.tabCars_SPA.Controls.Add(this.btnSortSpeed_SPA);
            this.tabCars_SPA.Controls.Add(this.btnSortBrand_SPA);
            this.tabCars_SPA.Controls.Add(this.labelCarsTitle_SPA);
            this.tabCars_SPA.Controls.Add(this.gridCars_SPA);
            this.tabCars_SPA.Controls.Add(this.btnAddCar_SPA);
            this.tabCars_SPA.Controls.Add(this.btnEditCar_SPA);
            this.tabCars_SPA.Controls.Add(this.btnDeleteCar_SPA);
            this.tabCars_SPA.Controls.Add(this.btnSave_SPA);
            this.tabCars_SPA.Location = new System.Drawing.Point(4, 25);
            this.tabCars_SPA.Name = "tabCars_SPA";
            this.tabCars_SPA.Size = new System.Drawing.Size(1092, 613);
            this.tabCars_SPA.Text = "🚙 Автомобили";

            // Элементы сортировки и фильтрации
            this.labelFilter_SPA.AutoSize = true;
            this.labelFilter_SPA.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelFilter_SPA.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.labelFilter_SPA.Location = new System.Drawing.Point(20, 20);
            this.labelFilter_SPA.Name = "labelFilter_SPA";
            this.labelFilter_SPA.Size = new System.Drawing.Size(61, 23);
            this.labelFilter_SPA.Text = "Поиск:";

            this.textBoxFilter_SPA.Location = new System.Drawing.Point(90, 20);
            this.textBoxFilter_SPA.Name = "textBoxFilter_SPA";
            this.textBoxFilter_SPA.Size = new System.Drawing.Size(200, 22);
            this.textBoxFilter_SPA.TabIndex = 0;

            this.btnFilter_SPA.BackColor = System.Drawing.Color.FromArgb(100, 149, 237);
            this.btnFilter_SPA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilter_SPA.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFilter_SPA.ForeColor = System.Drawing.Color.White;
            this.btnFilter_SPA.Location = new System.Drawing.Point(300, 18);
            this.btnFilter_SPA.Name = "btnFilter_SPA";
            this.btnFilter_SPA.Size = new System.Drawing.Size(100, 28);
            this.btnFilter_SPA.Text = "🔍 Фильтр";

            this.btnResetFilter_SPA.BackColor = System.Drawing.Color.FromArgb(220, 220, 220);
            this.btnResetFilter_SPA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetFilter_SPA.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnResetFilter_SPA.ForeColor = System.Drawing.Color.Black;
            this.btnResetFilter_SPA.Location = new System.Drawing.Point(410, 18);
            this.btnResetFilter_SPA.Name = "btnResetFilter_SPA";
            this.btnResetFilter_SPA.Size = new System.Drawing.Size(120, 28);
            this.btnResetFilter_SPA.Text = "🔄 Сбросить";

            this.btnSortBrand_SPA.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            this.btnSortBrand_SPA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSortBrand_SPA.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSortBrand_SPA.ForeColor = System.Drawing.Color.White;
            this.btnSortBrand_SPA.Location = new System.Drawing.Point(550, 18);
            this.btnSortBrand_SPA.Name = "btnSortBrand_SPA";
            this.btnSortBrand_SPA.Size = new System.Drawing.Size(130, 28);
            this.btnSortBrand_SPA.Text = "📚 По марке";

            this.btnSortSpeed_SPA.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            this.btnSortSpeed_SPA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSortSpeed_SPA.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSortSpeed_SPA.ForeColor = System.Drawing.Color.White;
            this.btnSortSpeed_SPA.Location = new System.Drawing.Point(690, 18);
            this.btnSortSpeed_SPA.Name = "btnSortSpeed_SPA";
            this.btnSortSpeed_SPA.Size = new System.Drawing.Size(130, 28);
            this.btnSortSpeed_SPA.Text = "⚡ По скорости";

            this.btnSortCapacity_SPA.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            this.btnSortCapacity_SPA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSortCapacity_SPA.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSortCapacity_SPA.ForeColor = System.Drawing.Color.White;
            this.btnSortCapacity_SPA.Location = new System.Drawing.Point(830, 18);
            this.btnSortCapacity_SPA.Name = "btnSortCapacity_SPA";
            this.btnSortCapacity_SPA.Size = new System.Drawing.Size(140, 28);
            this.btnSortCapacity_SPA.Text = "🏋️ По грузу";

            this.labelCarsTitle_SPA.AutoSize = true;
            this.labelCarsTitle_SPA.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.labelCarsTitle_SPA.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.labelCarsTitle_SPA.Location = new System.Drawing.Point(20, 60);
            this.labelCarsTitle_SPA.Name = "labelCarsTitle_SPA";
            this.labelCarsTitle_SPA.Size = new System.Drawing.Size(239, 32);
            this.labelCarsTitle_SPA.Text = "Список автомобилей";

            this.gridCars_SPA.BackgroundColor = System.Drawing.Color.White;
            this.gridCars_SPA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridCars_SPA.Location = new System.Drawing.Point(20, 100);
            this.gridCars_SPA.Name = "gridCars_SPA";
            this.gridCars_SPA.RowHeadersWidth = 51;
            this.gridCars_SPA.RowTemplate.Height = 24;
            this.gridCars_SPA.Size = new System.Drawing.Size(1050, 400);

            this.btnAddCar_SPA.BackColor = System.Drawing.Color.FromArgb(100, 149, 237);
            this.btnAddCar_SPA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCar_SPA.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddCar_SPA.ForeColor = System.Drawing.Color.White;
            this.btnAddCar_SPA.Location = new System.Drawing.Point(20, 520);
            this.btnAddCar_SPA.Name = "btnAddCar_SPA";
            this.btnAddCar_SPA.Size = new System.Drawing.Size(150, 40);
            this.btnAddCar_SPA.Text = "➕ Добавить";

            this.btnEditCar_SPA.BackColor = System.Drawing.Color.FromArgb(100, 149, 237);
            this.btnEditCar_SPA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditCar_SPA.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEditCar_SPA.ForeColor = System.Drawing.Color.White;
            this.btnEditCar_SPA.Location = new System.Drawing.Point(190, 520);
            this.btnEditCar_SPA.Name = "btnEditCar_SPA";
            this.btnEditCar_SPA.Size = new System.Drawing.Size(150, 40);
            this.btnEditCar_SPA.Text = "✏️ Изменить";

            this.btnDeleteCar_SPA.BackColor = System.Drawing.Color.FromArgb(255, 105, 97);
            this.btnDeleteCar_SPA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteCar_SPA.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDeleteCar_SPA.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCar_SPA.Location = new System.Drawing.Point(360, 520);
            this.btnDeleteCar_SPA.Name = "btnDeleteCar_SPA";
            this.btnDeleteCar_SPA.Size = new System.Drawing.Size(150, 40);
            this.btnDeleteCar_SPA.Text = "🗑️ Удалить";

            this.btnSave_SPA.BackColor = System.Drawing.Color.FromArgb(60, 179, 113);
            this.btnSave_SPA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave_SPA.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave_SPA.ForeColor = System.Drawing.Color.White;
            this.btnSave_SPA.Location = new System.Drawing.Point(920, 520);
            this.btnSave_SPA.Name = "btnSave_SPA";
            this.btnSave_SPA.Size = new System.Drawing.Size(150, 40);
            this.btnSave_SPA.Text = "💾 Сохранить";

            // Вкладка водителей
            this.tabDrivers_SPA.BackColor = System.Drawing.Color.FromArgb(245, 245, 255);
            this.tabDrivers_SPA.Controls.Add(this.labelDriversTitle_SPA);
            this.tabDrivers_SPA.Controls.Add(this.gridDrivers_SPA);
            this.tabDrivers_SPA.Location = new System.Drawing.Point(4, 25);
            this.tabDrivers_SPA.Name = "tabDrivers_SPA";
            this.tabDrivers_SPA.Size = new System.Drawing.Size(1092, 613);
            this.tabDrivers_SPA.Text = "👨‍✈️ Водители";

            this.labelDriversTitle_SPA.AutoSize = true;
            this.labelDriversTitle_SPA.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.labelDriversTitle_SPA.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.labelDriversTitle_SPA.Location = new System.Drawing.Point(20, 20);
            this.labelDriversTitle_SPA.Name = "labelDriversTitle_SPA";
            this.labelDriversTitle_SPA.Size = new System.Drawing.Size(216, 32);
            this.labelDriversTitle_SPA.Text = "Список водителей";

            this.gridDrivers_SPA.BackgroundColor = System.Drawing.Color.White;
            this.gridDrivers_SPA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridDrivers_SPA.Location = new System.Drawing.Point(20, 70);
            this.gridDrivers_SPA.Name = "gridDrivers_SPA";
            this.gridDrivers_SPA.RowHeadersWidth = 51;
            this.gridDrivers_SPA.RowTemplate.Height = 24;
            this.gridDrivers_SPA.Size = new System.Drawing.Size(1050, 500);

            // Вкладка статистики (пустая - график создаем в коде)
            this.tabStats_SPA.BackColor = System.Drawing.Color.FromArgb(245, 245, 255);
            this.tabStats_SPA.Location = new System.Drawing.Point(4, 25);
            this.tabStats_SPA.Name = "tabStats_SPA";
            this.tabStats_SPA.Size = new System.Drawing.Size(1092, 613);
            this.tabStats_SPA.Text = "📊 Статистика";

            // Меню
            this.menuStrip1_SPA.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1_SPA.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.файлToolStripMenuItem,
                this.помощьToolStripMenuItem});
            this.menuStrip1_SPA.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1_SPA.Name = "menuStrip1_SPA";
            this.menuStrip1_SPA.Size = new System.Drawing.Size(1100, 28);

            this.файлToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.открытьToolStripMenuItem,
                this.сохранитьToolStripMenuItem,
                this.выходToolStripMenuItem});
            this.файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            this.файлToolStripMenuItem.Size = new System.Drawing.Size(59, 24);
            this.файлToolStripMenuItem.Text = "Файл";

            this.открытьToolStripMenuItem.Name = "открытьToolStripMenuItem";
            this.открытьToolStripMenuItem.Size = new System.Drawing.Size(181, 26);
            this.открытьToolStripMenuItem.Text = "📂 Открыть";

            this.сохранитьToolStripMenuItem.Name = "сохранитьToolStripMenuItem";
            this.сохранитьToolStripMenuItem.Size = new System.Drawing.Size(181, 26);
            this.сохранитьToolStripMenuItem.Text = "💾 Сохранить";

            this.выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            this.выходToolStripMenuItem.Size = new System.Drawing.Size(181, 26);
            this.выходToolStripMenuItem.Text = "🚪 Выход";

            this.помощьToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.оПрограммеToolStripMenuItem});
            this.помощьToolStripMenuItem.Name = "помощьToolStripMenuItem";
            this.помощьToolStripMenuItem.Size = new System.Drawing.Size(83, 24);
            this.помощьToolStripMenuItem.Text = "Помощь";

            this.оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            this.оПрограммеToolStripMenuItem.Size = new System.Drawing.Size(199, 26);
            this.оПрограммеToolStripMenuItem.Text = "ℹ️ О программе";

            // Статус бар
            this.statusStrip1_SPA.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1_SPA.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.statusLabel_SPA});
            this.statusStrip1_SPA.Location = new System.Drawing.Point(0, 720);
            this.statusStrip1_SPA.Name = "statusStrip1_SPA";
            this.statusStrip1_SPA.Size = new System.Drawing.Size(1100, 30);

            this.statusLabel_SPA.Name = "statusLabel_SPA";
            this.statusLabel_SPA.Size = new System.Drawing.Size(320, 24);
            this.statusLabel_SPA.Text = "✨ Солдатова Полина | Вариант 8";

            // Завершение инициализации
            this.panelTop_SPA.ResumeLayout(false);
            this.panelTop_SPA.PerformLayout();
            this.tabControlMain_SPA.ResumeLayout(false);
            this.tabCars_SPA.ResumeLayout(false);
            this.tabCars_SPA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCars_SPA)).EndInit();
            this.tabDrivers_SPA.ResumeLayout(false);
            this.tabDrivers_SPA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDrivers_SPA)).EndInit();
            this.tabStats_SPA.ResumeLayout(false);
            this.menuStrip1_SPA.ResumeLayout(false);
            this.menuStrip1_SPA.PerformLayout();
            this.statusStrip1_SPA.ResumeLayout(false);
            this.statusStrip1_SPA.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}