using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace УП_попытка_номер_1
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Form6 loginForm = new Form6();
            if (loginForm.ShowDialog() == DialogResult.OK) // Успешная авторизация
            {
                Application.Run(new Form1()); // Запускаем главную форму
            }
            else
            {
                // Если авторизация не удалась, завершаем приложение
                Application.Exit();
            }
        }
    }
}
