using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace WindowsFormsApp1
{
    public partial class Authorizaton : Form
    {
        public Authorizaton()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void регистрацияToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection соединение = new SqlConnection(Properties.Settings.Default.Database1ConnectionString);

            SqlDataAdapter адаптер = new SqlDataAdapter("SELECT * FROM individ WHERE login = '" + textBox1.Text + "' AND password = '" + textBox2.Text + "'", соединение);

            Database1DataSet наборДанных = new Database1DataSet();

            // Заполняем набор данными из таблицы individ
            адаптер.Fill(наборДанных, "individ");

            // Проверяем, какая надпись на кнопке
            if (button1.Text == "Войти")
            {
                // Если пользователь найден
                if (наборДанных.Tables["individ"].Rows.Count > 0)
                {
                    // Проходим по всем найденным записям (обычно будет одна)
                    for (int i = 0; i < наборДанных.Tables["individ"].Rows.Count; i++)
                    {
                        // Проверяем, есть ли у пользователя роль
                        if (наборДанных.Tables["individ"].Rows[i]["id_role"].ToString() != "")
                        {
                            // Меняем интерфейс: скрываем поля ввода
                            button1.Text = "Выйти";

                            // Скрываем label'ы, если они есть на форме
                            // Если их нет - закомментируйте или удалите эти строки
                            // label1.Visible = false;
                            // label2.Visible = false;

                            textBox1.Visible = false;
                            textBox2.Visible = false;

                            // Получаем имя и отчество пользователя
                            string имя = наборДанных.Tables["individ"].Rows[i]["name"].ToString().Trim();
                            string отчество = наборДанных.Tables["individ"].Rows[i]["otch"].ToString().Trim();


                            string роль = наборДанных.Tables["individ"].Rows[i]["id_role"].ToString().Trim();

                            if (роль == "1") // Роль 1
                            {
                                MessageBox.Show("Для роли 1 форма не назначена");
                            }
                            else if (роль == "2") // Роль 2 - открываем просмотр
                            {
                               
                                if (Application.OpenForms["Form2"] == null)
                                {
                                    Form просмотр = new Form2(); 
                                    просмотр.Show();
                                    просмотр.Left = this.Left;
                                    просмотр.Top = this.Top;
                                    this.Hide();
                                }
                            }

                            
                            SqlDataAdapter адаптерРоли = new SqlDataAdapter("SELECT * FROM role WHERE id_role = '" + роль + "'", соединение);
                            Database1DataSet наборРолей = new Database1DataSet();
                            адаптерРоли.Fill(наборРолей, "Role");

                            
                        }
                    }
                }
                else
                {
                    // Если пользователь не найден
                    MessageBox.Show("Логин или пароль не верны");
                }
            }
            else 
            {
                
                button1.Text = "Войти";

                

                textBox1.Visible = true;
                textBox2.Visible = true;


                textBox1.Text = "";
                textBox2.Text = "";
            }

        }

        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form3 frm3 = new Form3();
            frm3.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
