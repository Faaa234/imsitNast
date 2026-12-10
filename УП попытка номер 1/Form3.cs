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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "nedviximostDataSet.Типы_обьектов1". При необходимости она может быть перемещена или удалена.
            this.типы_обьектов1TableAdapter.Fill(this.nedviximostDataSet.Типы_обьектов1);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
            Form nF3 = Application.OpenForms[0];
            nF3.Show(); // отображаем Form1 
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
                NedviximostDataSet.Типы_обьектов1Row newRow = this.nedviximostDataSet.Типы_обьектов1.NewТипы_обьектов1Row();
                newRow.Идентификатор_типа_обьекта = Convert.ToInt32(textBox1.Text); // тут я конвертирую в число
                newRow.Название_типа_обьекта = textBox2.Text;
                newRow.Категория_типа_обьекта = textBox3.Text;


                // Добавление в DataSet
                this.nedviximostDataSet.Типы_обьектов1.Rows.Add(newRow);

                // Сохранение в базу данных
                this.типы_обьектов1TableAdapter.Update(this.nedviximostDataSet.Типы_обьектов1);

                MessageBox.Show("Запись успешно добавлена в БД!");

                // Очистка полей
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();

                // Обновление данных на форме
                this.типы_обьектов1TableAdapter.Fill(this.nedviximostDataSet.Типы_обьектов1);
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
            this.типы_обьектов1TableAdapter.Update(this.nedviximostDataSet.Типы_обьектов1);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
