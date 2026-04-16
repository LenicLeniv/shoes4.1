using System;
using System.Collections.Concurrent;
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
    public partial class TovarControl : UserControl
    {
        public string Category { get; set; }
        public string Tovar_name { get; set; }
        public string Opisanie { get; set; }
        public string Producer { get; set; }
        public string Postavshik { get; set; }
        public int Cena { get; set; }
        public int ci { get; set; }
        public int Quantity { get; set; }
        public int Discount {get; set;}
        public int Total_sales {get; set;}
        public string Photo { get; set;}

        public TovarControl()
        {
            InitializeComponent();
        }
        public void SetLabels()
        {
            category.Text = "Категория товара:" + category;
            name_tovar.Text = "Название товара:" + Tovar_name;
            opisanie.Text = "Описание товара:" + Opisanie;
            producer.Text = "Производитель:" + Producer;
            postavshik.Text = "Поставщик:" + Postavshik;
            cena.Text = "Цена товара:" + Cena + "рпуб.";
            CI.Text = "Единица измерения" + ci;
            quantity.Text = "Количество товара:" + Quantity;
            discount.Text = "Скидка:" + Discount + "%";
            total_sales.Text = "Итоговая цена:" + Total_sales + "руб.";
            photo.ImageLocation = Path.Combine(Application.ExecutablePath, "images") + "\\" + Photo;
            if (Quantity == 0 )
            {
                quantity.ForeColor = Color.Blue;
            }
            if (Discount > 15)
            {
                discount.BackColor = ColorTranslator.FromHtml("#2E8B57");
            }
            if( Discount == 0 )
            {
                cena.Visible = false;
            }
            else
            {
                discount.Visible = true;
                cena.Font = new Font(cena.Font,FontStyle.Strikeout);
                cena.ForeColor = Color.Red;
            }
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
