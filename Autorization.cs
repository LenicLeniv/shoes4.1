using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Npgsql;
namespace shoes4
{
    public partial class Autorization : Form
    {
        string connectbd = "Username = postgres; Host = db.edu.cchgeu.ru; Port = 5432; Password = postgres; Database = shoes4";

        public Autorization()
        {
            InitializeComponent();
        }
        public void Aut()
        {
            using (NpgsqlConnection con = new NpgsqlConnection(connectbd))
            {
                con.Open();
                var sql = $@"SELECT roles.name_role, name_user, login, parol
	                                FROM public.users
	                                JOIN public.roles ON roles.id = users.fk_roles
                                    WHERE login = '{login.Text}' AND parol = '{parol.Text}'";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    MessageBox.Show("Успешная авторизация", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();
                    MainForm mainorm = new MainForm(reader.GetString(0), reader.GetString(1));
                    mainorm.Show();
                }
                else
                {
                    MessageBox.Show("Не верный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                con.Close();


            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void login_TextChanged(object sender, EventArgs e)
        {

        }
        private void vxod_click(object sender, MouseEventArgs e)
        {
            Aut();
        }

        private void vxod_guest_click(object sender, MouseEventArgs e)
        {
            this.Hide();
            MainForm mainform = new MainForm("Гость", "");
            mainform.Show();
        }
    }
}
