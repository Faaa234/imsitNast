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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "nedviximostDataSet.Район". При необходимости она может быть перемещена или удалена.
            this.районTableAdapter.Fill(this.nedviximostDataSet.Район);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
            Form nF2 = Application.OpenForms[0];
            nF2.Show(); // отображаю Form1 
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
                NedviximostDataSet.РайонRow newRow = this.nedviximostDataSet.Район.NewРайонRow();
                newRow.Идентификатор_района = Convert.ToInt32(textBox1.Text); // тут я конвертирую в число
                newRow.Название_района = textBox2.Text;
                newRow.Площадь_района = Convert.ToInt32(textBox3.Text);


                // Добавление в DataSet
                this.nedviximostDataSet.Район.Rows.Add(newRow);

                // Сохранение в базу данных
                this.районTableAdapter.Update(this.nedviximostDataSet.Район);

                MessageBox.Show("Запись успешно добавлена в БД!");

                // Очистка полей
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();

                // Обновление данных на форме
                this.районTableAdapter.Fill(this.nedviximostDataSet.Район);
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
            this.районTableAdapter.Update(this.nedviximostDataSet.Район);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
