using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace УП_попытка_номер_1
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "nedviximostDataSet.Обьекты". При необходимости она может быть перемещена или удалена.
            this.обьектыTableAdapter.Fill(this.nedviximostDataSet.Обьекты);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
            Form nF4 = Application.OpenForms[0];
            nF4.Show(); // отображаем Form1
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
                NedviximostDataSet.ОбьектыRow newRow = this.nedviximostDataSet.Обьекты.NewОбьектыRow();
                newRow.Идентификатор_обьекта = Convert.ToInt32(textBox1.Text); // тут я конвертирую в число
                newRow.Название_обьекта = textBox2.Text;
                newRow.Идентификатор_типа_обьекта = Convert.ToInt32(textBox3.Text);
                newRow.Идентификатор_района = Convert.ToInt32(textBox4.Text);
                newRow.Адрес_обьекта = textBox5.Text;
                newRow.Год_постройки_обьекта = Convert.ToInt32(textBox6.Text);
                newRow.Вместимость_обьекта = Convert.ToInt32(textBox7.Text);
                newRow.Организация = textBox8.Text;


                // Добавление в DataSet
                this.nedviximostDataSet.Обьекты.Rows.Add(newRow);

                // Сохранение в базу данных
                this.обьектыTableAdapter.Update(this.nedviximostDataSet.Обьекты);

                MessageBox.Show("Запись успешно добавлена в БД!");

                // Очистка полей
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();

                // Обновление данных на форме
                this.обьектыTableAdapter.Fill(this.nedviximostDataSet.Обьекты);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DataGridViewRow norow = this.dataGridView1.CurrentRow;
            this.dataGridView1.Rows.Remove(norow);
            this.обьектыTableAdapter.Update(this.nedviximostDataSet.Обьекты);
        }
    }
}
