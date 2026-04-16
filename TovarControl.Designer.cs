namespace shoes4
{
    partial class TovarControl
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            photo = new PictureBox();
            panel1 = new Panel();
            quantity = new Label();
            CI = new Label();
            cena = new Label();
            postavshik = new Label();
            producer = new Label();
            opisanie = new Label();
            name_tovar = new Label();
            category = new Label();
            discount = new Label();
            total_sales = new Label();
            ((System.ComponentModel.ISupportInitialize)photo).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // photo
            // 
            photo.Location = new Point(3, 3);
            photo.Name = "photo";
            photo.Size = new Size(134, 109);
            photo.TabIndex = 0;
            photo.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Chartreuse;
            panel1.Controls.Add(total_sales);
            panel1.Controls.Add(quantity);
            panel1.Controls.Add(CI);
            panel1.Controls.Add(cena);
            panel1.Controls.Add(postavshik);
            panel1.Controls.Add(producer);
            panel1.Controls.Add(opisanie);
            panel1.Controls.Add(name_tovar);
            panel1.Controls.Add(category);
            panel1.Location = new Point(143, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(432, 109);
            panel1.TabIndex = 1;
            panel1.Paint += panel1_Paint;
            // 
            // quantity
            // 
            quantity.AutoSize = true;
            quantity.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            quantity.Location = new Point(3, 90);
            quantity.Name = "quantity";
            quantity.Size = new Size(48, 15);
            quantity.TabIndex = 7;
            quantity.Text = "quantity";
            // 
            // CI
            // 
            CI.AutoSize = true;
            CI.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            CI.Location = new Point(3, 75);
            CI.Name = "CI";
            CI.Size = new Size(19, 15);
            CI.TabIndex = 6;
            CI.Text = "CI";
            // 
            // cena
            // 
            cena.AutoSize = true;
            cena.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            cena.Location = new Point(3, 60);
            cena.Name = "cena";
            cena.Size = new Size(28, 15);
            cena.TabIndex = 5;
            cena.Text = "cena";
            // 
            // postavshik
            // 
            postavshik.AutoSize = true;
            postavshik.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            postavshik.Location = new Point(3, 45);
            postavshik.Name = "postavshik";
            postavshik.Size = new Size(60, 15);
            postavshik.TabIndex = 4;
            postavshik.Text = "postavshik";
            // 
            // producer
            // 
            producer.AutoSize = true;
            producer.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            producer.Location = new Point(3, 30);
            producer.Name = "producer";
            producer.Size = new Size(50, 15);
            producer.TabIndex = 3;
            producer.Text = "producer";
            // 
            // opisanie
            // 
            opisanie.AutoSize = true;
            opisanie.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            opisanie.Location = new Point(3, 15);
            opisanie.Name = "opisanie";
            opisanie.Size = new Size(47, 15);
            opisanie.TabIndex = 2;
            opisanie.Text = "opisanie";
            // 
            // name_tovar
            // 
            name_tovar.AutoSize = true;
            name_tovar.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            name_tovar.Location = new Point(129, 0);
            name_tovar.Name = "name_tovar";
            name_tovar.Size = new Size(63, 15);
            name_tovar.TabIndex = 1;
            name_tovar.Text = "name_tovar";
            // 
            // category
            // 
            category.AutoSize = true;
            category.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            category.Location = new Point(3, 0);
            category.Name = "category";
            category.Size = new Size(97, 15);
            category.TabIndex = 0;
            category.Text = "Категория товара";
            // 
            // discount
            // 
            discount.BorderStyle = BorderStyle.Fixed3D;
            discount.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            discount.Location = new Point(581, 3);
            discount.Name = "discount";
            discount.Size = new Size(91, 109);
            discount.TabIndex = 0;
            discount.Text = "Скидка";
            discount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // total_sales
            // 
            total_sales.AutoSize = true;
            total_sales.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            total_sales.Location = new Point(96, 60);
            total_sales.Name = "total_sales";
            total_sales.Size = new Size(58, 15);
            total_sales.TabIndex = 8;
            total_sales.Text = "total_sales";
            // 
            // TovarControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(discount);
            Controls.Add(panel1);
            Controls.Add(photo);
            Name = "TovarControl";
            Size = new Size(675, 115);
            ((System.ComponentModel.ISupportInitialize)photo).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox photo;
        private Panel panel1;
        private Label discount;
        private Label quantity;
        private Label CI;
        private Label cena;
        private Label postavshik;
        private Label producer;
        private Label opisanie;
        private Label name_tovar;
        private Label category;
        private Label total_sales;
    }
}
