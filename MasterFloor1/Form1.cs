using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MasterFloor1
{
    public partial class Form1 : Form
    {
        private string userRole;
        private MasterFloorDBEntities dbContext;
        private int? currentPartnerId;
        private string currentUserName;

        public Form1(string username, string role)
        {
            InitializeComponent();
            dbContext = new MasterFloorDBEntities();

            currentUserName = username;
            userRole = role;

            UpdateUserName(username);

            ConfigureTabAccess();

            if (role == "Партнер")
            {
                currentPartnerId = GetPartnerIdByLogin(username);
            }


            LoadProductsData();
            LoadUsersData();
            LoadEmployeesData();
            LoadSuppliersData();
            LoadPartnersData();
            LoadMaterialsData();
            LoadWarehousesData();
            LoadMaterialsForProductsData();
            LoadRolesData();
            LoadPositionsData();
            LoadOrdersData();
            ConfigureButtonVisibility();
            LoadSalesHistoryData();

        }

        public int? GetPartnerIdByLogin(string login)
        {
            try
            {
                var partner = dbContext.Партнеры.FirstOrDefault(p => p.ИНН == login);
                if (partner != null)
                {
                    return partner.Id_partner;
                }
                else
                {
                    MessageBox.Show("Партнер с таким ИНН не найден в системе!", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка получения данных партнера: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public void ConfigureTabAccess()
        {
            if (userRole == "Партнер")
            {
                RemoveTabPage(tabPage3);
                RemoveTabPage(tabPage10);
                RemoveTabPage(tabPage1);
                RemoveTabPage(tabPage11);
                RemoveTabPage(tabPage5);
                RemoveTabPage(tabPage6);
                RemoveTabPage(tabPage7);
                RemoveTabPage(tabPage8);
                RemoveTabPage(tabPage9);
                RemoveTabPage(tabPage12);

                button6.Visible = false;
                button5.Visible = false;
                button4.Visible = false;
            }
            else if (userRole == "Менеджер")
            {

            }
            else if (userRole == "Аналитик")
            {
                RemoveTabPage(tabPage3);
                RemoveTabPage(tabPage10);
                RemoveTabPage(tabPage1);
                RemoveTabPage(tabPage11);
                RemoveTabPage(tabPage5);
                RemoveTabPage(tabPage6);
                RemoveTabPage(tabPage7);
                RemoveTabPage(tabPage9);
                RemoveTabPage(tabPage4);
                RemoveTabPage(tabPage8);

                button6.Visible = false;
                button5.Visible = false;
                button4.Visible = false;
            }
        }

        private void RemoveTabPage(TabPage tabPage)
        {
            if (tabControl1.TabPages.Contains(tabPage))
            {
                tabControl1.TabPages.Remove(tabPage);
            }
        }

        public void ConfigureButtonVisibility()
        {
            if (userRole == "Менеджер")
            {
                button38.Visible = true;    // Подтвердить заявку
                button37.Visible = false;  // Оплатить (скрыта)
                button8.Visible = false; // Сохранить (скрыта)
            }
            else if (userRole == "Партнер")
            {
                // Для партнера: видна кнопка оплатить и создать, скрыта кнопка подтвердить
                button38.Visible = false;   // Подтвердить заявку (скрыта)
                button37.Visible = true;   // Оплатить
                button8.Visible = true;  // Сохранить
            }
        }

        private void UpdateUserName(string username)
        {
            //label1.Text = $"Добро пожаловать, {username}!";
        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите продукцию для обновления!", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Получаем артикул из выбранной строки
                var selectedRow = dataGridView2.SelectedRows[0];
                string articleNumber = selectedRow.Cells["Article_number"].Value.ToString();

                // Находим продукт в базе данных
                var product = dbContext.Продукция.Find(articleNumber);
                if (product == null)
                {
                    MessageBox.Show("Выбранная продукция не найдена в базе данных!", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Обновляем поля (артикул не меняем)
                product.Тип = textBox23.Text.Trim();
                product.Наименование = textBox20.Text.Trim();
                product.Описание = textBox27.Text.Trim();

                // Обновляем числовые поля
                if (decimal.TryParse(textBox25.Text, out decimal minCost))
                    product.Минимальная_стоимость_для_партнера = minCost;

                if (decimal.TryParse(textBox24.Text, out decimal length))
                    product.Длина_упаковки = length;
                else
                    product.Длина_упаковки = null;

                if (decimal.TryParse(textBox22.Text, out decimal width))
                    product.Ширина_упаковки = width;
                else
                    product.Ширина_упаковки = null;

                if (decimal.TryParse(textBox19.Text, out decimal height))
                    product.Высота_упаковки = height;
                else
                    product.Высота_упаковки = null;

                if (decimal.TryParse(textBox34.Text, out decimal weightWithout))
                    product.Вес_без_упаковки = weightWithout;
                else
                    product.Вес_без_упаковки = null;

                if (decimal.TryParse(textBox35.Text, out decimal weightWith))
                    product.Вес_с_упаковкой = weightWith;
                else
                    product.Вес_с_упаковкой = null;

                product.Номер_сертификата_качества = textBox28.Text.Trim();
                product.Номер_стандарта = textBox29.Text.Trim();

                if (int.TryParse(textBox30.Text, out int prodTime))
                    product.Время_изготовления = prodTime;
                else
                    product.Время_изготовления = null;

                if (decimal.TryParse(textBox31.Text, out decimal costPrice))
                    product.Себестоимость = costPrice;

                if (int.TryParse(textBox32.Text, out int workshop))
                    product.Номер_цеха = workshop;
                else
                    product.Номер_цеха = null;

                if (int.TryParse(textBox33.Text, out int workers))
                    product.Количество_человек_на_производстве = workers;
                else
                    product.Количество_человек_на_производстве = null;

                if (int.TryParse(textBox1.Text, out int stockQuantity))
                    product.Количество_на_складе = stockQuantity;

                // Сохраняем изменения
                dbContext.SaveChanges();

                // Обновляем DataGridView
                LoadProductsData();

                MessageBox.Show("Данные продукции обновлены!", "Успех",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления продукции: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadProductsData()
        {
            try
            {
                var products = dbContext.Продукция
                    .Select(p => new
                    {
                        p.Article_number,
                        p.Тип,
                        p.Наименование,
                        p.Описание,
                        p.Минимальная_стоимость_для_партнера,
                        p.Длина_упаковки,
                        p.Ширина_упаковки,
                        p.Высота_упаковки,
                        p.Вес_без_упаковки,
                        p.Вес_с_упаковкой,
                        p.Номер_сертификата_качества,
                        p.Номер_стандарта,
                        p.Время_изготовления,
                        p.Себестоимость,
                        p.Номер_цеха,
                        p.Количество_человек_на_производстве,
                        p.Количество_на_складе
                    })
                    .ToList();

                dataGridView2.DataSource = products;
                dataGridView2.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки продукции: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void LoadUsersData()
        {
            try
            {
                var users = dbContext.Пользователи
                    .Select(u => new
                    {
                        u.Id_user,
                        u.Id_role,
                        u.Логин,
                        u.Пароль
                    })
                    .ToList();

                dataGridView3.DataSource = users;
                dataGridView3.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRolesData()
        {
            try
            {
                var roles = dbContext.Роли
                    .Select(u => new
                    {
                        u.Наименование,
                        u.Id_role,
                        u.Описание

                    })
                    .ToList();

                dataGridView10.DataSource = roles;
                dataGridView10.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки ролей: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadEmployeesData()
        {
            try
            {
                var employees = dbContext.Сотрудники
                    .Include(e => e.Должности)
                    .Select(e => new
                    {
                        e.Id_emloyee,
                        e.Id_record,
                        e.ФИО,
                        e.Дата_рождения,
                        e.Паспортные_данные,
                        e.Банковские_реквизиты,
                        e.Наличие_семьи,
                        e.Состояние_здоровья
                    })
                    .ToList();

                dataGridView4.DataSource = employees;
                dataGridView4.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

                if (dataGridView4.Columns["Дата_рождения"] != null)
                {
                    dataGridView4.Columns["Дата_рождения"].DefaultCellStyle.Format = "dd.MM.yyyy";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void LoadSuppliersData()
        {
            try
            {
                var suppliers = dbContext.Поставщики
                    .Select(s => new
                    {
                        s.Id_provider,
                        s.Тип,
                        s.Наименование,
                        s.ИНН,
                        s.Юридический_адрес,
                        s.Контактные_данные,
                        s.Рейтинг
                    })
                    .ToList();

                dataGridView5.DataSource = suppliers;
                dataGridView5.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPartnersData()
        {
            try
            {
                var partners = dbContext.Партнеры
                    .Select(p => new
                    {
                        p.Id_partner,
                        p.Тип,
                        p.Наименование_компании,
                        p.Юридический_адрес,
                        p.ИНН,
                        p.ФИО_директора,
                        p.Телефон,
                        p.Email,
                        p.Рейтинг,
                        p.Места_продаж
                    })
                    .ToList();

                dataGridView6.DataSource = partners;
                dataGridView6.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки партнеров: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMaterialsData()
        {
            try
            {
                var materials = dbContext.Материалы
                    .Include(m => m.Поставщики)
                    .Select(m => new
                    {
                        m.Id_material,
                        m.Тип,
                        m.Наименование,
                        m.Количество_в_упаковке,
                        m.Единица_измерения,
                        m.Описание,
                        m.Стоимость,
                        m.Количество_на_складе,
                        m.Минимальное_допустимое_количество,
                        Поставщик = m.Поставщики.Наименование,
                        m.Id_provider
                    })
                    .ToList();

                dataGridView7.DataSource = materials;
                dataGridView7.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

                if (dataGridView7.Columns.Count > 0)
                {

                    dataGridView7.Columns["Стоимость"].DefaultCellStyle.Format = "N2";
                    dataGridView7.Columns["Количество_в_упаковке"].DefaultCellStyle.Format = "N2";
                    dataGridView7.Columns["Количество_на_складе"].DefaultCellStyle.Format = "N2";
                    dataGridView7.Columns["Минимальное_допустимое_количество"].DefaultCellStyle.Format = "N2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки материалов: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadWarehousesData()
        {
            try
            {
                var warehouses = dbContext.Склады
                    .Select(w => new
                    {
                        w.Id_warehouse,
                        w.Наименование,
                        w.Адрес,
                        w.Площадь
                    })
                    .ToList();

                dataGridView8.DataSource = warehouses;
                dataGridView8.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки складов: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPositionsData()
        {
            try
            {
                var positions = dbContext.Должности
                    .Select(p => new
                    {
                        p.Id_record,
                        p.Наименование,
                        p.Допуски_к_оборудованию,
                        p.Примечания
                    })
                    .ToList();

                dataGridView11.DataSource = positions;
                dataGridView11.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки должностей: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMaterialsForProductsData()
        {
            try
            {
                var materialsForProducts = dbContext.Материалы_для_продукции
                    .Include(mp => mp.Продукция)
                    .Include(mp => mp.Материалы)
                    .Include(mp => mp.Материалы.Поставщики)
                    .Select(mp => new
                    {
                        mp.Id_record,
                        mp.Article_number,
                        Наименование_продукции = mp.Продукция.Наименование,
                        Тип_продукции = mp.Продукция.Тип,
                        mp.Id_material,
                        Наименование_материала = mp.Материалы.Наименование,
                        Тип_материала = mp.Материалы.Тип,
                        mp.Количество_материала,
                        mp.Материалы.Единица_измерения,
                        Поставщик_материала = mp.Материалы.Поставщики.Наименование,
                        Стоимость_материала = mp.Материалы.Стоимость,
                        Общая_стоимость_материалов = mp.Количество_материала * mp.Материалы.Стоимость
                    })
                    .ToList();

                dataGridView9.DataSource = materialsForProducts;
                dataGridView9.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

                if (dataGridView9.Columns.Count > 0)
                {
                    dataGridView9.Columns["Количество_материала"].DefaultCellStyle.Format = "N2";
                    dataGridView9.Columns["Стоимость_материала"].DefaultCellStyle.Format = "N2";
                    dataGridView9.Columns["Общая_стоимость_материалов"].DefaultCellStyle.Format = "N2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки материалов для продукции: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (tabControl1.SelectedTab != null && tabControl1.SelectedTab.Controls.Contains(dataGridView4))
            //{
            //    // RefreshEmployeesData(); // Раскомментировать если нужно обновлять при каждом переходе
            //}
        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void button15_Click(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {


        }

        private void dataGridView4_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView4.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridView4.SelectedRows[0];

                textBox14.Text = selectedRow.Cells["ФИО"].Value?.ToString() ?? "";

                if (selectedRow.Cells["Дата_рождения"].Value != null &&
                    DateTime.TryParse(selectedRow.Cells["Дата_рождения"].Value.ToString(), out DateTime birthDate))
                {
                    textBox16.Text = birthDate.ToString("dd.MM.yyyy");
                }
                else
                {
                    textBox16.Text = "";
                }

                numericUpDown1.Text = selectedRow.Cells["Id_record"].Value?.ToString() ?? "1";
                textBox12.Text = selectedRow.Cells["Паспортные_данные"].Value?.ToString() ?? "";
                textBox13.Text = selectedRow.Cells["Банковские_реквизиты"].Value?.ToString() ?? "";
                textBox15.Text = selectedRow.Cells["Наличие_семьи"].Value?.ToString() ?? "";
                textBox17.Text = selectedRow.Cells["Состояние_здоровья"].Value?.ToString() ?? "";

            }
        }

        private void dataGridView3_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView3.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridView3.SelectedRows[0];

                numericUpDown2.Text = selectedRow.Cells["Id_role"].Value?.ToString() ?? "1";
                textBox21.Text = selectedRow.Cells["Логин"].Value?.ToString() ?? "";
                textBox18.Text = selectedRow.Cells["Пароль"].Value?.ToString() ?? "";
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridView2.SelectedRows[0];

                textBox26.Text = selectedRow.Cells["Article_number"].Value?.ToString() ?? "";
                textBox23.Text = selectedRow.Cells["Тип"].Value?.ToString() ?? "";
                textBox20.Text = selectedRow.Cells["Наименование"].Value?.ToString() ?? "";
                textBox27.Text = selectedRow.Cells["Описание"].Value?.ToString() ?? "";


                textBox25.Text = selectedRow.Cells["Минимальная_стоимость_для_партнера"].Value?.ToString() ?? "";
                textBox24.Text = selectedRow.Cells["Длина_упаковки"].Value?.ToString() ?? "";
                textBox22.Text = selectedRow.Cells["Ширина_упаковки"].Value?.ToString() ?? "";
                textBox19.Text = selectedRow.Cells["Высота_упаковки"].Value?.ToString() ?? "";
                textBox34.Text = selectedRow.Cells["Вес_без_упаковки"].Value?.ToString() ?? "";
                textBox35.Text = selectedRow.Cells["Вес_с_упаковкой"].Value?.ToString() ?? "";


                textBox28.Text = selectedRow.Cells["Номер_сертификата_качества"].Value?.ToString() ?? "";
                textBox29.Text = selectedRow.Cells["Номер_стандарта"].Value?.ToString() ?? "";
                textBox30.Text = selectedRow.Cells["Время_изготовления"].Value?.ToString() ?? "";
                textBox31.Text = selectedRow.Cells["Себестоимость"].Value?.ToString() ?? "";
                textBox32.Text = selectedRow.Cells["Номер_цеха"].Value?.ToString() ?? "";
                textBox33.Text = selectedRow.Cells["Количество_человек_на_производстве"].Value?.ToString() ?? "";
                textBox1.Text = selectedRow.Cells["Количество_на_складе"].Value?.ToString() ?? "";
            }
        }

        private void dataGridView5_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView5.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridView5.SelectedRows[0];

                textBox56.Text = selectedRow.Cells["Тип"].Value?.ToString() ?? "";
                textBox40.Text = selectedRow.Cells["Наименование"].Value?.ToString() ?? "";
                textBox37.Text = selectedRow.Cells["ИНН"].Value?.ToString() ?? "";
                textBox58.Text = selectedRow.Cells["Юридический_адрес"].Value?.ToString() ?? "";
                textBox57.Text = selectedRow.Cells["Контактные_данные"].Value?.ToString() ?? "";
                textBox39.Text = selectedRow.Cells["Рейтинг"].Value?.ToString() ?? "";
            }
        }

        private void dataGridView6_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView6.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridView6.SelectedRows[0];

                textBox50.Text = selectedRow.Cells["Тип"].Value?.ToString() ?? "";
                textBox48.Text = selectedRow.Cells["Наименование_компании"].Value?.ToString() ?? "";
                textBox53.Text = selectedRow.Cells["Юридический_адрес"].Value?.ToString() ?? "";
                textBox54.Text = selectedRow.Cells["ИНН"].Value?.ToString() ?? "";
                textBox52.Text = selectedRow.Cells["ФИО_директора"].Value?.ToString() ?? "";
                textBox51.Text = selectedRow.Cells["Телефон"].Value?.ToString() ?? "";
                textBox49.Text = selectedRow.Cells["Email"].Value?.ToString() ?? "";
                textBox47.Text = selectedRow.Cells["Рейтинг"].Value?.ToString() ?? "";
                textBox55.Text = selectedRow.Cells["Места_продаж"].Value?.ToString() ?? "";
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            try
            {
                var newSupplier = new Поставщики
                {
                    Тип = textBox56.Text,
                    Наименование = textBox40.Text,
                    ИНН = textBox37.Text,
                    Юридический_адрес = textBox58.Text,
                    Контактные_данные = textBox57.Text,
                    Рейтинг = int.TryParse(textBox39.Text, out int rating) ? rating : 0
                };

                dbContext.Поставщики.Add(newSupplier);
                dbContext.SaveChanges();

                // Обновляем DataGridView
                LoadSuppliersData();
                ClearSupplierFields();
                MessageBox.Show("Поставщик успешно добавлен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления поставщика: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Обновление поставщика
        private void button18_Click(object sender, EventArgs e)
        {
            if (dataGridView5.SelectedRows.Count > 0)
            {
                try
                {
                    // Получаем ID из выбранной строки DataGridView
                    var selectedRow = dataGridView5.SelectedRows[0];
                    int supplierId = Convert.ToInt32(selectedRow.Cells["Id_provider"].Value);

                    var supplier = dbContext.Поставщики.Find(supplierId);
                    if (supplier != null)
                    {
                        supplier.Тип = textBox56.Text;
                        supplier.Наименование = textBox40.Text;
                        supplier.ИНН = textBox37.Text;
                        supplier.Юридический_адрес = textBox58.Text;
                        supplier.Контактные_данные = textBox57.Text;
                        supplier.Рейтинг = int.TryParse(textBox39.Text, out int rating) ? rating : 0;

                        dbContext.SaveChanges();

                        // Обновляем DataGridView
                        LoadSuppliersData();
                        MessageBox.Show("Данные поставщика обновлены!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка обновления поставщика: {ex.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите поставщика для обновления!", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Удаление поставщика
        private void button16_Click(object sender, EventArgs e)
        {
            if (dataGridView5.SelectedRows.Count > 0)
            {
                try
                {
                    // Получаем ID из выбранной строки DataGridView
                    var selectedRow = dataGridView5.SelectedRows[0];
                    int supplierId = Convert.ToInt32(selectedRow.Cells["Id_provider"].Value);

                    var supplier = dbContext.Поставщики.Find(supplierId);
                    if (supplier != null)
                    {
                        var result = MessageBox.Show("Вы уверены, что хотите удалить этого поставщика?",
                                                   "Подтверждение удаления",
                                                   MessageBoxButtons.YesNo,
                                                   MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            dbContext.Поставщики.Remove(supplier);
                            dbContext.SaveChanges();

                            // Обновляем DataGridView
                            LoadSuppliersData();
                            ClearSupplierFields();
                            MessageBox.Show("Поставщик удален!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления поставщика: {ex.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите поставщика для удаления!", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearSupplierFields()
        {
            textBox56.Text = "";
            textBox40.Text = "";
            textBox37.Text = "";
            textBox58.Text = "";
            textBox57.Text = "";
            textBox39.Text = "";
        }

        private void ClearPartnerFields()
        {
            textBox50.Text = "";
            textBox48.Text = "";
            textBox53.Text = "";
            textBox54.Text = "";
            textBox52.Text = "";
            textBox51.Text = "";
            textBox49.Text = "";
            textBox47.Text = "";
            textBox55.Text = "";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверяем обязательные поля
                if (string.IsNullOrWhiteSpace(textBox21.Text) || string.IsNullOrWhiteSpace(textBox18.Text))
                {
                    MessageBox.Show("Заполните логин и пароль!", "Внимание",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Проверяем уникальность логина
                bool loginExists = dbContext.Пользователи.Any(u => u.Логин == textBox21.Text);
                if (loginExists)
                {
                    MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var newUser = new Пользователи
                {
                    Id_role = (int)numericUpDown2.Value,
                    Логин = textBox21.Text,
                    Пароль = textBox18.Text // В реальном приложении пароль должен хэшироваться!
                };

                dbContext.Пользователи.Add(newUser);
                dbContext.SaveChanges();

                // Обновляем DataGridView
                LoadUsersData();
                ClearUserFields();
                MessageBox.Show("Пользователь успешно добавлен!", "Успех",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления пользователя: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (dataGridView3.SelectedRows.Count > 0)
            {
                try
                {
                    // Получаем ID из выбранной строки DataGridView
                    var selectedRow = dataGridView3.SelectedRows[0];
                    int userId = Convert.ToInt32(selectedRow.Cells["Id_user"].Value);

                    // Проверяем обязательные поля
                    if (string.IsNullOrWhiteSpace(textBox21.Text) || string.IsNullOrWhiteSpace(textBox18.Text))
                    {
                        MessageBox.Show("Заполните логин и пароль!", "Внимание",
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var user = dbContext.Пользователи.Find(userId);
                    if (user != null)
                    {
                        // Проверяем уникальность логина (исключая текущего пользователя)
                        bool loginExists = dbContext.Пользователи
                            .Any(u => u.Логин == textBox21.Text && u.Id_user != userId);

                        if (loginExists)
                        {
                            MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка",
                                          MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        user.Id_role = (int)numericUpDown2.Value;
                        user.Логин = textBox21.Text;
                        user.Пароль = textBox18.Text; // В реальном приложении пароль должен хэшироваться!

                        dbContext.SaveChanges();

                        // Обновляем DataGridView
                        LoadUsersData();
                        MessageBox.Show("Данные пользователя обновлены!", "Успех",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка обновления пользователя: {ex.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для обновления!", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void ClearUserFields()
        {
            numericUpDown2.Value = 1;
            textBox21.Text = "";
            textBox18.Text = "";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (dataGridView3.SelectedRows.Count > 0)
            {
                try
                {
                    // Получаем ID из выбранной строки DataGridView
                    var selectedRow = dataGridView3.SelectedRows[0];
                    int userId = Convert.ToInt32(selectedRow.Cells["Id_user"].Value);

                    var user = dbContext.Пользователи.Find(userId);
                    if (user != null)
                    {
                        // Запрещаем удаление самого себя (если нужно)
                        // if (userId == currentUserId) { ... }

                        var result = MessageBox.Show("Вы уверены, что хотите удалить этого пользователя?",
                                                   "Подтверждение удаления",
                                                   MessageBoxButtons.YesNo,
                                                   MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            dbContext.Пользователи.Remove(user);
                            dbContext.SaveChanges();

                            // Обновляем DataGridView
                            LoadUsersData();
                            ClearUserFields();
                            MessageBox.Show("Пользователь удален!", "Успех",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления пользователя: {ex.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для удаления!", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button21_Click(object sender, EventArgs e)
        {
            if (dataGridView6.SelectedRows.Count > 0)
            {
                try
                {
                    // Получаем ID из выбранной строки DataGridView
                    var selectedRow = dataGridView6.SelectedRows[0];
                    int partnerId = Convert.ToInt32(selectedRow.Cells["Id_partner"].Value);

                    var partner = dbContext.Партнеры.Find(partnerId);
                    if (partner != null)
                    {
                        partner.Тип = textBox50.Text;
                        partner.Наименование_компании = textBox48.Text;
                        partner.Юридический_адрес = textBox53.Text;
                        partner.ИНН = textBox54.Text;
                        partner.ФИО_директора = textBox52.Text;
                        partner.Телефон = textBox51.Text;
                        partner.Email = textBox49.Text;
                        partner.Рейтинг = int.TryParse(textBox47.Text, out int rating) ? rating : 0;
                        partner.Места_продаж = textBox55.Text;

                        dbContext.SaveChanges();

                        // Обновляем DataGridView
                        LoadPartnersData();
                        MessageBox.Show("Данные партнера обновлены!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка обновления партнера: {ex.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите партнера для обновления!", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button19_Click(object sender, EventArgs e)
        {
            if (dataGridView6.SelectedRows.Count > 0)
            {
                try
                {
                    // Получаем ID из выбранной строки DataGridView
                    var selectedRow = dataGridView6.SelectedRows[0];
                    int partnerId = Convert.ToInt32(selectedRow.Cells["Id_partner"].Value);

                    var partner = dbContext.Партнеры.Find(partnerId);
                    if (partner != null)
                    {
                        var result = MessageBox.Show("Вы уверены, что хотите удалить этого партнера?",
                                                   "Подтверждение удаления",
                                                   MessageBoxButtons.YesNo,
                                                   MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            dbContext.Партнеры.Remove(partner);
                            dbContext.SaveChanges();

                            // Обновляем DataGridView
                            LoadPartnersData();
                            ClearPartnerFields();
                            MessageBox.Show("Партнер удален!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления партнера: {ex.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите партнера для удаления!", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button20_Click(object sender, EventArgs e)
        {
            try
            {
                var newPartner = new Партнеры
                {
                    Тип = textBox50.Text,
                    Наименование_компании = textBox48.Text,
                    Юридический_адрес = textBox53.Text,
                    ИНН = textBox54.Text,
                    ФИО_директора = textBox52.Text,
                    Телефон = textBox51.Text,
                    Email = textBox49.Text,
                    Рейтинг = int.TryParse(textBox47.Text, out int rating) ? rating : 0,
                    Места_продаж = textBox55.Text
                };

                dbContext.Партнеры.Add(newPartner);
                dbContext.SaveChanges();

                // Обновляем DataGridView
                LoadPartnersData();
                ClearPartnerFields();
                MessageBox.Show("Партнер успешно добавлен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления партнера: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void groupBox16_Enter(object sender, EventArgs e)
        {

        }


        private void LoadOrdersData()
        {
            try
            {
                List<object> orders = new List<object>();

                if (userRole == "Партнер" && currentPartnerId.HasValue)
                {
                    // Только заявки партнера
                    var partnerOrders = dbContext.Заявки
                        .Where(z => z.Id_partner == currentPartnerId.Value)
                        .Include(z => z.Партнеры)
                        .Include(z => z.Сотрудники) // Добавляем включение данных сотрудника
                        .ToList();

                    foreach (var order in partnerOrders)
                    {
                        orders.Add(new
                        {
                            order.Id_application,
                            order.Id_partner,
                            Партнер = order.Партнеры?.Наименование_компании,
                            order.Id_emloyee, // ID сотрудника
                            order.Дата_создания,
                            order.Статус,
                            order.Желаемая_дата_доставки,
                            order.Ориентировочная_дата_производства, // Ориентировочная дата производства
                            order.Дата_отправки, // Дата отправки
                            order.Крайний_срок_предоплаты // Крайний срок предоплаты
                        });
                    }
                }
                else if (userRole == "Менеджер")
                {
                    // Все заявки для менеджера
                    var allOrders = dbContext.Заявки
                        .Include(z => z.Партнеры)
                        .ToList();

                    foreach (var order in allOrders)
                    {
                        orders.Add(new
                        {
                            order.Id_application,
                            order.Id_partner,
                            Партнер = order.Партнеры?.Наименование_компании,
                            order.Id_emloyee, // ID сотрудника
                            order.Дата_создания,
                            order.Статус,
                            order.Желаемая_дата_доставки,
                            order.Ориентировочная_дата_производства, // Ориентировочная дата производства
                            order.Дата_отправки, // Дата отправки
                            order.Крайний_срок_предоплаты // Крайний срок предоплаты
                        });
                    }
                }

                dataGridView1.DataSource = orders;

                // Автоматическое изменение размера столбцов
                dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заявок: {ex.Message}");
                dataGridView1.DataSource = new List<object>();
            }
        }

        
        private void button8_Click(object sender, EventArgs e)
        {
            if (!currentPartnerId.HasValue)
            {
                MessageBox.Show("Не удалось определить данные партнера!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var partner = dbContext.Партнеры.Find(currentPartnerId.Value);
                if (partner == null)
                {
                    MessageBox.Show("Данные партнера не найдены!", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (partner.Рейтинг == null)
                {
                    MessageBox.Show("У вашей компании не установлен рейтинг!", "Внимание",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var createOrderForm = new AddApplicationForm(currentPartnerId.Value, currentUserName, dbContext))
                {
                    // Добавляем обработчик события закрытия формы
                    createOrderForm.FormClosed += (s, args) =>
                    {
                        // Обновляем данные после закрытия формы добавления заявки
                        LoadOrdersData();
                    };

                    createOrderForm.ShowDialog();

                }

                MessageBox.Show("Заявка успешно создана и отправлена на рассмотрение!", "Успех",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании заявки: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button33_Click(object sender, EventArgs e)
        {
            if (dataGridView10.SelectedRows.Count > 0)
            {
                try
                {
                    // Получаем ID из выбранной строки DataGridView
                    var selectedRow = dataGridView10.SelectedRows[0];
                    int roleId = Convert.ToInt32(selectedRow.Cells["Id_role"].Value);

                    // Проверяем обязательные поля
                    if (string.IsNullOrWhiteSpace(textBox41.Text))
                    {
                        MessageBox.Show("Введите наименование роли!", "Внимание",
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var role = dbContext.Роли.Find(roleId);
                    if (role != null)
                    {
                        // Проверяем уникальность наименования роли (исключая текущую роль)
                        bool roleExists = dbContext.Роли
                            .Any(r => r.Наименование == textBox41.Text && r.Id_role != roleId);

                        if (roleExists)
                        {
                            MessageBox.Show("Роль с таким наименованием уже существует!", "Ошибка",
                                          MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        role.Наименование = textBox41.Text;
                        role.Описание = textBox38.Text;

                        dbContext.SaveChanges();

                        // Обновляем DataGridView
                        LoadRolesData();
                        MessageBox.Show("Данные роли обновлены!", "Успех",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка обновления роли: {ex.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите роль для обновления!", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button32_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox41.Text))
            {
                MessageBox.Show("Введите наименование роли!");
                return;
            }

            try
            {
                // Проверяем уникальность
                bool roleExists = dbContext.Роли.Any(r => r.Наименование == textBox41.Text);
                if (roleExists)
                {
                    MessageBox.Show("Роль с таким наименованием уже существует!");
                    return;
                }

                var newRole = new Роли
                {
                    Наименование = textBox41.Text,
                    Описание = textBox38.Text
                };

                dbContext.Роли.Add(newRole);
                dbContext.SaveChanges();

                // Обновляем DataGridView и очищаем поля
                LoadRolesData();
                ClearRoleFields();
                MessageBox.Show("Роль успешно добавлена!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления роли: {ex.Message}");
            }
        }
        private void ClearRoleFields()
        {
            textBox41.Text = "";
            textBox38.Text = "";
        }


        private void button31_Click(object sender, EventArgs e)
        {
            if (dataGridView10.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите роль для удаления!");
                return;
            }

            try
            {
                var selectedRow = dataGridView10.SelectedRows[0];
                int roleId = Convert.ToInt32(selectedRow.Cells["Id_role"].Value);

                var role = dbContext.Роли.Find(roleId);
                if (role != null)
                {
                    var result = MessageBox.Show("Вы уверены, что хотите удалить эту роль?",
                                               "Подтверждение удаления",
                                               MessageBoxButtons.YesNo,
                                               MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        dbContext.Роли.Remove(role);
                        dbContext.SaveChanges();

                        LoadRolesData();
                        ClearRoleFields();
                        MessageBox.Show("Роль удалена!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления роли: {ex.Message}");
            }
        }

        private void dataGridView10_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView10.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridView10.SelectedRows[0];

                textBox41.Text = selectedRow.Cells["Наименование"].Value?.ToString() ?? "";
                textBox38.Text = selectedRow.Cells["Описание"].Value?.ToString() ?? "";
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            
            if (dataGridView1.SelectedRows.Count > 0)
            {
                try
                {
                    var selectedRow = dataGridView1.SelectedRows[0];
                    int applicationId = Convert.ToInt32(selectedRow.Cells["Id_application"].Value);

                    // Загружаем полные данные заявки из базы данных
                    var application = dbContext.Заявки
                        .Include(a => a.Партнеры)
                        .Include(a => a.Сотрудники)
                        .Include(a => a.Содержание_заявки)
                        .FirstOrDefault(a => a.Id_application == applicationId);

                    if (application != null)
                    {
                        // Заполняем элементы управления данными из заявки
                        FillApplicationForm(application);
                    }

                  
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки данных заявки: {ex.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                
            }
        }

        private void FillApplicationForm(Заявки application)
        {
            try
            {
                // Статус - label64 (берется из таблицы Заявки, поле Статус)
                label64.Text = application.Статус ?? "Не указан";

                // Текстовые поля
                textBox46.Text = application.Id_partner.ToString();
                textBox45.Text = application.Id_emloyee?.ToString() ?? "";
                textBox36.Text = GetTotalQuantity(application).ToString();
                textBox44.Text = application.Скидка_партнера?.ToString("N2") ?? "0";
                textBox43.Text = application.Итоговая_стоимость?.ToString("N2") ?? "0";
                textBox42.Text = application.Сумма_предоплаты?.ToString("N2") ?? "0";

                // Дата-тайм пикеры
                // Желаемая дата отправки
                if (application.Желаемая_дата_доставки.HasValue)
                {
                    dateTimePicker1.Value = application.Желаемая_дата_доставки.Value;
                    dateTimePicker1.Checked = true;
                }
                else
                {
                    dateTimePicker1.Checked = false;
                }

                // Ориентировочная дата производства
                if (application.Ориентировочная_дата_производства.HasValue)
                {
                    dateTimePicker3.Value = application.Ориентировочная_дата_производства.Value;
                    dateTimePicker3.Checked = true;
                }
                else
                {
                    dateTimePicker3.Checked = false;
                }

                // Дата отправки
                if (application.Дата_отправки.HasValue)
                {
                    dateTimePicker4.Value = application.Дата_отправки.Value;
                    dateTimePicker4.Checked = true;
                }
                else
                {
                    dateTimePicker4.Checked = false;
                }

                // Крайний срок предоплаты
                if (application.Крайний_срок_предоплаты.HasValue)
                {
                    dateTimePicker5.Value = application.Крайний_срок_предоплаты.Value;
                    dateTimePicker5.Checked = true;
                }
                else
                {
                    dateTimePicker5.Checked = false;
                }

                // Комбо-бокс с номерами продуктов
                FillProductsComboBox(application);
                CheckApplicationStatusAndUpdateButton();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка заполнения формы: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetTotalQuantity(Заявки application)
        {
            if (application.Содержание_заявки != null && application.Содержание_заявки.Any())
            {
                return application.Содержание_заявки.Sum(s => s.Количество);
            }
            return 0;
        }

        private void FillProductsComboBox(Заявки application)
        {
            try
            {
                comboBox1.Items.Clear();

                if (application.Содержание_заявки != null && application.Содержание_заявки.Any())
                {
                    foreach (var content in application.Содержание_заявки)
                    {
                        // Получаем информацию о продукте для отображения
                        var product = dbContext.Продукция.FirstOrDefault(p => p.Article_number == content.Article_number);
                        string productName = product?.Наименование ?? "Неизвестный продукт";
                        string productInfo = $"{content.Article_number} - {productName} ({content.Количество} шт.)";
                        comboBox1.Items.Add(productInfo);
                    }

                    if (comboBox1.Items.Count > 0)
                    {
                        comboBox1.SelectedIndex = 0;
                    }
                }
                else
                {
                    comboBox1.Items.Add("Нет данных о продукции");
                    comboBox1.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка заполнения списка продуктов: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void button38_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заявку для подтверждения!", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var selectedRow = dataGridView1.SelectedRows[0];
                int applicationId = Convert.ToInt32(selectedRow.Cells["Id_application"].Value);

                var application = dbContext.Заявки.Find(applicationId);
                if (application != null)
                {
                    // Проверяем, что заявка еще не подтверждена
                    if (application.Статус == "Подтверждена")
                    {
                        MessageBox.Show("Заявка уже подтверждена!", "Внимание",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        button38.Enabled = false;
                        return;
                    }

                    // Проверяем заполненность всех полей перед подтверждением
                    if (!AreAllFieldsFilled())
                    {
                        MessageBox.Show("Не все поля заполнены корректно!",
                                      "Ошибка заполнения",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Сохраняем все данные из формы в БД
                    SaveApplicationData(application);

                    // Меняем статус на "Подтверждена"
                    application.Статус = "Подтверждена";

                    // Сохраняем изменения
                    dbContext.SaveChanges();

                    // Обновляем DataGridView и форму
                    LoadOrdersData();
                    UpdateFormAfterConfirmation();

                    MessageBox.Show("Заявка успешно подтверждена!", "Успех",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подтверждения заявки: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Метод для сохранения всех данных из формы в БД
        private void SaveApplicationData(Заявки application)
        {
            // Сохраняем данные из текстовых полей
            if (int.TryParse(textBox46.Text, out int partnerId))
                application.Id_partner = partnerId;

            // Сохраняем ID сотрудника из текстового поля
            if (!string.IsNullOrWhiteSpace(textBox45.Text))
            {
                if (int.TryParse(textBox45.Text, out int employeeId))
                {
                    // Проверяем, что сотрудник существует в БД
                    var employeeExists = dbContext.Сотрудники.Any(emp => emp.Id_emloyee == employeeId);
                    if (employeeExists)
                    {
                        application.Id_emloyee = employeeId;
                    }
                    else
                    {
                        throw new Exception("Сотрудник с указанным ID не существует в базе данных!");
                    }
                }
                else
                {
                    throw new Exception("ID сотрудника должен быть числом!");
                }
            }
            else
            {
                application.Id_emloyee = null;
            }

            if (decimal.TryParse(textBox44.Text, out decimal discount))
                application.Скидка_партнера = discount;

            if (decimal.TryParse(textBox43.Text, out decimal totalCost))
                application.Итоговая_стоимость = totalCost;

            if (decimal.TryParse(textBox42.Text, out decimal prepayment))
                application.Сумма_предоплаты = prepayment;

            // Сохраняем данные из DateTimePicker'ов
            application.Желаемая_дата_доставки = dateTimePicker1.Checked ? dateTimePicker1.Value : (DateTime?)null;
            application.Ориентировочная_дата_производства = dateTimePicker3.Checked ? dateTimePicker3.Value : (DateTime?)null;
            application.Дата_отправки = dateTimePicker4.Checked ? dateTimePicker4.Value : (DateTime?)null;
            application.Крайний_срок_предоплаты = dateTimePicker5.Checked ? dateTimePicker5.Value : (DateTime?)null;
        }

        // Метод для проверки заполненности всех полей
        private bool AreAllFieldsFilled()
        {
            // Проверяем обязательные текстовые поля
            if (string.IsNullOrWhiteSpace(textBox46.Text) || // id_partner
                string.IsNullOrWhiteSpace(textBox45.Text) || // id_employee
                string.IsNullOrWhiteSpace(textBox44.Text) || // скидка
                string.IsNullOrWhiteSpace(textBox43.Text) || // итоговая стоимость
                string.IsNullOrWhiteSpace(textBox42.Text) || // сумма предоплаты
                string.IsNullOrWhiteSpace(textBox36.Text))   // количество
                return false;

            // Проверяем, что числовые поля содержат корректные значения
            if (!int.TryParse(textBox46.Text, out _) ||
                !int.TryParse(textBox45.Text, out int employeeId) ||
                !decimal.TryParse(textBox44.Text, out _) ||
                !decimal.TryParse(textBox43.Text, out _) ||
                !decimal.TryParse(textBox42.Text, out _) ||
                !int.TryParse(textBox36.Text, out _))
                return false;

            // Проверяем, что сотрудник с указанным ID существует
            var employeeExists = dbContext.Сотрудники.Any(emp => emp.Id_emloyee == employeeId);
            if (!employeeExists)
                return false;

            // Проверяем, что все DateTimePicker'ы имеют корректные даты (если отмечены)
            if (dateTimePicker1.Checked && dateTimePicker1.Value < DateTime.Now.Date)
                return false;

            if (dateTimePicker3.Checked && dateTimePicker3.Value < DateTime.Now.Date)
                return false;

            if (dateTimePicker4.Checked && dateTimePicker4.Value < DateTime.Now.Date)
                return false;

            if (dateTimePicker5.Checked && dateTimePicker5.Value < DateTime.Now.Date)
                return false;

            // Проверяем, что в комбобоксе продуктов есть выбранный элемент
            if (comboBox1.SelectedIndex < 0)
                return false;

            return true;
        }

        // Метод для обновления формы после подтверждения
        private void UpdateFormAfterConfirmation()
        {
            // Делаем кнопку неактивной после подтверждения
            button38.Enabled = false;

            // Обновляем статус на форме
            label64.Text = "Подтверждена";

            // Блокируем поля для редактирования
            SetFormFieldsEnabled(false);
        }

        // Метод для блокировки/разблокировки полей формы
        private void SetFormFieldsEnabled(bool enabled)
        {
            textBox46.Enabled = enabled;
            textBox45.Enabled = enabled; // текстовое поле для id_employee
            textBox44.Enabled = enabled;
            textBox43.Enabled = enabled;
            textBox42.Enabled = enabled;
            textBox36.Enabled = enabled;
            dateTimePicker1.Enabled = enabled;
            dateTimePicker3.Enabled = enabled;
            dateTimePicker4.Enabled = enabled;
            dateTimePicker5.Enabled = enabled;
            comboBox1.Enabled = enabled;
        }

        private void CheckApplicationStatusAndUpdateButton()
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridView1.SelectedRows[0];
                string status = selectedRow.Cells["Статус"].Value?.ToString() ?? "";

                if (userRole == "Менеджер")
                {
                    // Для менеджера
                    if (status == "Подтверждена" || status == "Предоплата внесена")
                    {
                        button38.Enabled = false;
                        SetFormFieldsEnabled(false);
                    }
                    else if (status == "На рассмотрении")
                    {
                        button38.Enabled = true;
                        SetFormFieldsEnabled(true);
                    }
                    else
                    {
                        button38.Enabled = false;
                        SetFormFieldsEnabled(false);
                    }
                }
                else if (userRole == "Партнер")
                {
                    // Для партнера
                    if (status == "Подтверждена")
                    {
                        button37.Enabled = true;   // Можно внести предоплату (только для статуса "Подтверждена")
                        SetFormFieldsEnabled(true);
                    }
                    else if (status == "На рассмотрении")
                    {
                        button37.Enabled = false;  // Нельзя внести предоплату
                        SetFormFieldsEnabled(true);
                    }
                    else if (status == "Предоплата внесена")
                    {
                        button37.Enabled = false;  // Предоплата уже внесена
                        SetFormFieldsEnabled(false);
                    }
                    else
                    {
                        button37.Enabled = false;
                        SetFormFieldsEnabled(false);
                    }
                }
            }
            else
            {
                // Если нет выбранной строки, отключаем все кнопки
                button38.Enabled = false;
                button37.Enabled = false;
            }
        }



        private void button37_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заявку для внесения предоплаты!", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var selectedRow = dataGridView1.SelectedRows[0];
                int applicationId = Convert.ToInt32(selectedRow.Cells["Id_application"].Value);

                var application = dbContext.Заявки.Find(applicationId);
                if (application != null)
                {

                    // Подтверждение действия
                    var result = MessageBox.Show("Вы уверены, что хотите внести предоплату по этой заявке?",
                                               "Подтверждение внесения предоплаты",
                                               MessageBoxButtons.YesNo,
                                               MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        // Меняем статус на "Предоплата внесена"
                        application.Статус = "Предоплата внесена";

                        // Сохраняем изменения
                        dbContext.SaveChanges();

                        // Обновляем DataGridView
                        LoadOrdersData();

                        // Обновляем статус на форме
                        label64.Text = "Предоплата внесена";

                        MessageBox.Show("Предоплата успешно внесена!", "Успех",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при внесении предоплаты: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSalesHistoryData()
        {
            try
            {
                var salesHistory = dbContext.История_продаж
                    .Include(sh => sh.Заявки)
                    .Include(sh => sh.Заявки.Партнеры)
                    .Include(sh => sh.Заявки.Содержание_заявки)
                    .Include(sh => sh.Заявки.Содержание_заявки.Select(sc => sc.Продукция))
                    .Select(sh => new
                    {
                        sh.Id_record,
                        sh.Дата_продажи,
                        sh.Сумма_продажи,
                        sh.Id_application,
                        ИНН_партнера = sh.Заявки.Партнеры.ИНН,
                        Партнер = sh.Заявки.Партнеры.Наименование_компании,
                        Продукция = sh.Заявки.Содержание_заявки.Select(sc => new
                        {
                            Наименование = sc.Продукция.Наименование,
                            Количество = sc.Количество,
                            ArticleNumber = sc.Article_number
                        }).FirstOrDefault()
                    })
                    .OrderByDescending(sh => sh.Дата_продажи)
                    .ToList();

                // Преобразуем данные для отображения
                var displayData = salesHistory.Select(sh => new
                {
                    sh.Id_record,
                    sh.Дата_продажи,
                    sh.Сумма_продажи,
                    sh.Id_application,
                    sh.ИНН_партнера,
                    sh.Партнер,
                    Наименование_продукции = sh.Продукция?.Наименование ?? "Не указано",
                    Количество = sh.Продукция?.Количество ?? 0,
                    Article_Number = sh.Продукция?.ArticleNumber ?? "Не указан"
                }).ToList();

                dataGridView12.DataSource = displayData;

                // Настраиваем внешний вид DataGridView
                dataGridView12.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

                // Форматируем колонки
                if (dataGridView12.Columns["Дата_продажи"] != null)
                {
                    dataGridView12.Columns["Дата_продажи"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }

                if (dataGridView12.Columns["Сумма_продажи"] != null)
                {
                    dataGridView12.Columns["Сумма_продажи"].DefaultCellStyle.Format = "N2";
                    dataGridView12.Columns["Сумма_продажи"].HeaderText = "Сумма продажи (руб.)";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории продаж: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dataGridView12_SelectionChanged(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            string inn = textBox9.Text.Trim();

            if (string.IsNullOrWhiteSpace(inn))
            {
                MessageBox.Show("Введите ИНН");
                return;
            }

            try
            {
                // Поиск партнера
                var partner = dbContext.Партнеры.FirstOrDefault(p => p.ИНН == inn);

                if (partner == null)
                {
                    MessageBox.Show("Партнер не найден");
                    return;
                }

                // Загрузка истории продаж
                var sales = dbContext.История_продаж
                    .Where(s => s.Заявки.Id_partner == partner.Id_partner)
                    .Select(s => new
                    {
                        Дата = s.Дата_продажи,
                        Сумма = s.Сумма_продажи,
                        Заявка = s.Id_application,
                        Продукт = s.Заявки.Содержание_заявки.FirstOrDefault().Продукция.Наименование,
                        Колво = s.Заявки.Содержание_заявки.FirstOrDefault().Количество
                    })
                    .ToList();

                dataGridView12.DataSource = sales;

                MessageBox.Show($"Найдено записей: {sales.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void button39_Click(object sender, EventArgs e)
        {
            string inn = textBox7.Text.Trim();

            if (string.IsNullOrWhiteSpace(inn))
            {
                MessageBox.Show("Введите ИНН партнера");
                return;
            }

            try
            {
                // Поиск партнера
                var partner = dbContext.Партнеры.FirstOrDefault(p => p.ИНН == inn);

                if (partner == null)
                {
                    MessageBox.Show("Партнер не найден");
                    return;
                }

                // Показываем только найденного партнера в DataGridView
                var filteredPartners = dbContext.Партнеры
                    .Where(p => p.ИНН == inn)
                    .Select(p => new
                    {
                        p.Id_partner,
                        p.Тип,
                        p.Наименование_компании,
                        p.Юридический_адрес,
                        p.ИНН,
                        p.ФИО_директора,
                        p.Телефон,
                        p.Email,
                        p.Рейтинг,
                        p.Места_продаж
                    })
                    .ToList();

                dataGridView6.DataSource = filteredPartners;

                MessageBox.Show($"Найден партнер: {partner.Наименование_компании}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}");
            }
        }

        private void tabPage6_Click(object sender, EventArgs e)
        {

        }

        private void button43_Click(object sender, EventArgs e)
        {
            textBox7.Text = "";
            LoadPartnersData();
        }

        private void button44_Click(object sender, EventArgs e)
        {
            textBox9.Text = "";
            LoadSalesHistoryData();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверяем обязательные поля
                if (string.IsNullOrWhiteSpace(textBox26.Text))
                {
                    MessageBox.Show("Введите артикул продукции!", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBox20.Text))
                {
                    MessageBox.Show("Введите наименование продукции!", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBox23.Text))
                {
                    MessageBox.Show("Введите тип продукции!", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Проверяем, существует ли уже продукт с таким артикулом
                string articleNumber = textBox26.Text.Trim();
                var existingProduct = dbContext.Продукция.Find(articleNumber);
                if (existingProduct != null)
                {
                    MessageBox.Show("Продукция с таким артикулом уже существует!", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Создаем новую продукцию
                var newProduct = new Продукция();
                newProduct.Article_number = articleNumber;
                newProduct.Тип = textBox23.Text.Trim();
                newProduct.Наименование = textBox20.Text.Trim();
                newProduct.Описание = textBox27.Text.Trim();

                // Обрабатываем числовые поля
                if (decimal.TryParse(textBox25.Text, out decimal minCost))
                    newProduct.Минимальная_стоимость_для_партнера = minCost;
                else
                    newProduct.Минимальная_стоимость_для_партнера = 0;

                if (decimal.TryParse(textBox24.Text, out decimal length))
                    newProduct.Длина_упаковки = length;

                if (decimal.TryParse(textBox22.Text, out decimal width))
                    newProduct.Ширина_упаковки = width;

                if (decimal.TryParse(textBox19.Text, out decimal height))
                    newProduct.Высота_упаковки = height;

                if (decimal.TryParse(textBox34.Text, out decimal weightWithout))
                    newProduct.Вес_без_упаковки = weightWithout;

                if (decimal.TryParse(textBox35.Text, out decimal weightWith))
                    newProduct.Вес_с_упаковкой = weightWith;

                newProduct.Номер_сертификата_качества = textBox28.Text.Trim();
                newProduct.Номер_стандарта = textBox29.Text.Trim();

                if (int.TryParse(textBox30.Text, out int prodTime))
                    newProduct.Время_изготовления = prodTime;

                if (decimal.TryParse(textBox31.Text, out decimal costPrice))
                    newProduct.Себестоимость = costPrice;
                else
                    newProduct.Себестоимость = 0;

                if (int.TryParse(textBox32.Text, out int workshop))
                    newProduct.Номер_цеха = workshop;

                if (int.TryParse(textBox33.Text, out int workers))
                    newProduct.Количество_человек_на_производстве = workers;

                if (int.TryParse(textBox1.Text, out int stockQuantity))
                    newProduct.Количество_на_складе = stockQuantity;
                else
                    newProduct.Количество_на_складе = 0;

                // Добавляем в базу данных
                dbContext.Продукция.Add(newProduct);
                dbContext.SaveChanges();

                // Обновляем DataGridView
                LoadProductsData();
                ClearProductFields();

                MessageBox.Show("Продукция успешно добавлена!", "Успех",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления продукции: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void ClearProductFields()
        {
            textBox26.Text = "";
            textBox23.Text = "";
            textBox20.Text = "";
            textBox27.Text = "";
            textBox25.Text = "";
            textBox24.Text = "";
            textBox22.Text = "";
            textBox19.Text = "";
            textBox34.Text = "";
            textBox35.Text = "";
            textBox28.Text = "";
            textBox29.Text = "";
            textBox30.Text = "";
            textBox31.Text = "";
            textBox32.Text = "";
            textBox33.Text = "";
            textBox1.Text = "";
        }

        private void dataGridView12_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

       

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите продукцию для удаления!", "Внимание",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Получаем артикул из выбранной строки
                var selectedRow = dataGridView2.SelectedRows[0];
                string articleNumber = selectedRow.Cells["Article_number"].Value.ToString();
                string productName = selectedRow.Cells["Наименование"].Value.ToString();

                // Подтверждение удаления
                var result = MessageBox.Show($"Вы уверены, что хотите удалить продукцию:\n" +
                                           $"{productName} (артикул: {articleNumber})?",
                                           "Подтверждение удаления",
                                           MessageBoxButtons.YesNo,
                                           MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Находим продукт в базе данных
                    var product = dbContext.Продукция.Find(articleNumber);
                    if (product != null)
                    {
                        // Проверяем, нет ли связанных записей
                        bool hasRelatedRecords = false;
                        foreach (var item in dbContext.Содержание_заявки)
                        {
                            if (item.Article_number == articleNumber)
                            {
                                hasRelatedRecords = true;
                                break;
                            }
                        }

                        if (hasRelatedRecords)
                        {
                            MessageBox.Show("Невозможно удалить продукцию, так как она используется в заявках!", "Ошибка",
                                          MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Проверяем материалы для продукции
                        foreach (var item in dbContext.Материалы_для_продукции)
                        {
                            if (item.Article_number == articleNumber)
                            {
                                hasRelatedRecords = true;
                                break;
                            }
                        }

                        if (hasRelatedRecords)
                        {
                            MessageBox.Show("Невозможно удалить продукцию, так как для нее указаны материалы!", "Ошибка",
                                          MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Удаляем продукцию
                        dbContext.Продукция.Remove(product);
                        dbContext.SaveChanges();

                        // Обновляем DataGridView и очищаем поля
                        LoadProductsData();
                        ClearProductFields();

                        MessageBox.Show("Продукция успешно удалена!", "Успех",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления продукции: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button27_Click(object sender, EventArgs e)
        {

        }
    }
}
