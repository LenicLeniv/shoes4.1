using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace shoes4
{
    public partial class MainForm : Form
    {
        string connectbd = "Username = postgres; Host = db.edu.cchgeu.ru; Port = 5432; Password = postgres; Database = shoes4";

        public string Role { get; set; }
        public string Nam { get; set; }

        public MainForm(string rol, string nam)
        {
            InitializeComponent();
            this.Role = rol;
            this.Nam = nam;
            role.Text = rol;
            name.Text = nam;
            if (rol == "Менеджер")
            {
                tovarupdate.Visible = false;
                orderupdate.Visible = false;
            }
            if (rol == "Авторизированный клиент" || rol == "Гость")
            {
                poisklabel.Visible = false;
                poiskTextBox.Visible = false;
                postavshikLabel.Visible = false;
                comboBoxpostavshik.Visible = false;
                tovar.Visible = false;
                tovarupdate.Visible = false;
                orderupdate.Visible = false;
                order.Visible = false;
            }
            Tovar();
        }
        public void Tovar()
        {
            using (NpgsqlConnection con = new NpgsqlConnection(connectbd))
            {
                con.Open();
                string sql = @"SELECT tovar_name.name_tovar, cena, postavshik.name_postavshik, producer.name_producer, category.name_category, discount, how_much, opisanie, photo,
	                                ROUND (cena * (100 - discount)/100,2) AS total_sales
	                                FROM public.tovar
	                                JOIN public.tovar_name ON tovar_name.id = tovar.fk_name_tovar
	                                JOIN public.postavshik ON postavshik.id = tovar.fk_postavshik
	                                JOIN public.producer ON producer.id = tovar.fk_producer
	                                JOIN public.category ON category.id = tovar.fk_category";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                {
                    flowLayoutPanel1.Controls.Clear();
                    while (reader.Read())
                    {
                        TovarControl tovar = new TovarControl();
                        tovar.Tovar_name = reader.GetString(0);
                        tovar.Cena = reader.GetInt32(1);
                        tovar.Postavshik = reader.GetString(2);
                        tovar.Producer = reader.GetString(3);
                        tovar.Category = reader.GetString(4);
                        tovar.Discount = reader.GetInt32(5);
                        tovar.Quantity = reader.GetInt32(6);
                        tovar.Opisanie = reader.GetString(7);
                        tovar.Photo = reader.IsDBNull(8) ? "picture.png" : reader.GetString(8);
                        tovar.Total_sales = reader.GetInt32(9);
                        tovar.SetLabels();
                        flowLayoutPanel1.Controls.Add(tovar);

                    }

                }
                con.Close();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void escape_Click(object sender, EventArgs e)
        {
            this.Hide();
            Autorization autorization = new Autorization();
            autorization.Show();
        }

        private void role_Click(object sender, EventArgs e)
        {

        }

        private void order_MouseClick(object sender, MouseEventArgs e)
        {
            OrderUpdateForm form = new OrderUpdateForm();
            form.Show();
        }
    }
}
