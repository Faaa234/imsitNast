using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace УП_попытка_номер_1
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "nedviximostDataSet.Проверки". При необходимости она может быть перемещена или удалена.
            this.проверкиTableAdapter.Fill(this.nedviximostDataSet.Проверки);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверка заполнения полей
                if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                    string.IsNullOrWhiteSpace(textBox2.Text))
                {
                    MessageBox.Show("Заполните обязательные поля!");
                    return;
                }

                // Создание новой строки
                NedviximostDataSet.ПроверкиRow newRow = this.nedviximostDataSet.Проверки.NewПроверкиRow();
                newRow.Идентификатор_проверки = Convert.ToInt32(textBox1.Text); // тут я конвертирую в число
                newRow.Идентификатор_обьекта = Convert.ToInt32(textBox2.Text);
                newRow.Дата_проверки_обьекта = Convert.ToDateTime(textBox3.Text);
                newRow.Проверяющий = textBox4.Text;
                newRow.Результат = textBox5.Text;


                // Добавление в DataSet
                this.nedviximostDataSet.Проверки.Rows.Add(newRow);

                // Сохранение в базу данных
                this.проверкиTableAdapter.Update(this.nedviximostDataSet.Проверки);

                MessageBox.Show("Запись успешно добавлена в БД!");

                // Очистка полей
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();

                // Обновление данных на форме
                this.проверкиTableAdapter.Fill(this.nedviximostDataSet.Проверки);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
            Form nF5 = Application.OpenForms[0];
            nF5.Show(); // отображаем Form1
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DataGridViewRow norow = this.dataGridView1.CurrentRow;
            this.dataGridView1.Rows.Remove(norow);
            this.проверкиTableAdapter.Update(this.nedviximostDataSet.Проверки);
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
