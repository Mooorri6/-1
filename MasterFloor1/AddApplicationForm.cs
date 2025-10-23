using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MasterFloor1
{
    public partial class AddApplicationForm: Form
    {
        private MasterFloorDBEntities dbContext;
        private int partnerId;
        private string partnerINN;
        private decimal discountRate;
        private decimal totalCost;
        private decimal prepaymentAmount;
        public AddApplicationForm(int partnerId, string partnerINN, MasterFloorDBEntities dbContext)
        {
            InitializeComponent();
            this.dbContext = dbContext;
            this.partnerId = partnerId;
            this.partnerINN = partnerINN;
            InitializeForm();
        }

        private void InitializeForm()
        {
            LoadProductsComboBox();

            dateTimePicker1.MinDate = DateTime.Now.AddDays(7);

            label10.Text = partnerId.ToString();

  
            var partner = dbContext.Партнеры.Find(partnerId);
            CalculateAndSetDiscount();
        }

        private void LoadProductsComboBox()
        {
            try
            {
                var products = dbContext.Продукция
                    .Select(p => new
                    {
                        p.Article_number,
                        p.Наименование,
                        p.Минимальная_стоимость_для_партнера,
                        p.Количество_на_складе
                    })
                    .ToList();

                comboBox1.DataSource = products;
                comboBox1.DisplayMember = "Наименование";
                comboBox1.ValueMember = "Article_number";
                comboBox1.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки продуктов: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalculateAndSetDiscount()
        {
            try
            {
                // Рассчитываем общий объем продаж партнера
                decimal totalSales = CalculateTotalSales();

                // Рассчитываем скидку на основе объема продаж
                discountRate = CalculateDiscount(totalSales);

                // Отображаем скидку и объем продаж
                label11.Text = $"{discountRate}%";

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка расчета скидки: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                discountRate = 0;
                label11.Text = "0%";
            }
        }

        private decimal CalculateTotalSales()
        {
            // Суммируем все продажи партнера из истории продаж
            var totalSales = dbContext.История_продаж
                .Where(s => s.Заявки.Id_partner == partnerId)
                .Sum(s => s.Сумма_продажи);

            return totalSales;
        }

        private decimal CalculateDiscount(decimal totalSales)
        {
            // Логика расчета скидки по объему продаж
            if (totalSales >= 300000)
                return 15.0m;  // 15% скидка
            else if (totalSales >= 50000)
                return 10.0m;  // 10% скидка
            else if (totalSales >= 10000)
                return 5.0m;   // 5% скидка
            else
                return 0.0m;   // 0% скидка
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.SelectedValue == null)
                {
                    MessageBox.Show("Выберите продукт!", "Внимание",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(textBox6.Text, out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Введите корректное количество!", "Внимание",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Получаем выбранный продукт
                string articleNumber = comboBox1.SelectedValue.ToString();
                var product = dbContext.Продукция.Find(articleNumber);

                if (product == null)
                {
                    MessageBox.Show("Выбранный продукт не найден!", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ПРОВЕРКА НАЛИЧИЯ НА СКЛАДЕ
                int availableQuantity = product.Количество_на_складе;
                if (quantity > availableQuantity)
                {
                    MessageBox.Show($"Недостаточно продукции на складе!\n" +
                                  $"Запрошено: {quantity} шт.\n" +
                                  $"Доступно: {availableQuantity} шт.",
                                  "Недостаточно товара",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Рассчитываем стоимость
                decimal baseCost = product.Минимальная_стоимость_для_партнера * quantity;
                totalCost = baseCost * (1 - discountRate / 100);
                prepaymentAmount = totalCost * 0.3m; // 30% предоплата

                // Обновляем лейблы
                label13.Text = totalCost.ToString("N2");
                label12.Text = prepaymentAmount.ToString("N2");

                // Активируем кнопку отправки
                button8.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка расчета: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            try
            {
                if (totalCost == 0)
                {
                    MessageBox.Show("Сначала выполните расчет стоимости!", "Внимание",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBox1.SelectedValue == null)
                {
                    MessageBox.Show("Выберите продукт!", "Внимание",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(textBox6.Text, out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Введите корректное количество!", "Внимание",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var order = new Заявки
                {
                    Id_partner = partnerId,
                    Дата_создания = DateTime.Now,
                    Статус = "На рассмотрении",
                    Желаемая_дата_доставки = dateTimePicker1.Value,
                    Скидка_партнера = discountRate,
                    Итоговая_стоимость = totalCost,
                    Сумма_предоплаты = prepaymentAmount
                };

                dbContext.Заявки.Add(order);
                dbContext.SaveChanges();

                var orderContent = new Содержание_заявки
                {
                    Id_application = order.Id_application,
                    Article_number = comboBox1.SelectedValue.ToString(),
                    Количество = quantity
                };

                dbContext.Содержание_заявки.Add(orderContent);
                dbContext.SaveChanges();


                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отправки заявки: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.SelectedItem != null)
                {
                    // Получаем выбранный продукт
                    var selectedProduct = comboBox1.SelectedItem as dynamic;
                    if (selectedProduct != null)
                    {
                        int stockQuantity = selectedProduct.Количество_на_складе;
                        label16.Text = $"Количество на складе: {stockQuantity} шт.";
                    }
                }
                else
                {
                    label16.Text = "Количество на складе: -";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка получения количества на складе: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                label16.Text = "Количество на складе: ошибка";
            }
        }
    }
}
