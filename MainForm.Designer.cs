namespace shoes4
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            pictureBox1 = new PictureBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            role = new Label();
            name = new Label();
            poisklabel = new Label();
            postavshikLabel = new Label();
            tovar = new Button();
            tovarupdate = new Button();
            order = new Button();
            orderupdate = new Button();
            escape = new Button();
            poiskTextBox = new TextBox();
            comboBoxpostavshik = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.ErrorImage = (Image)resources.GetObject("pictureBox1.ErrorImage");
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(120, 93);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = Color.Chartreuse;
            flowLayoutPanel1.Location = new Point(0, 99);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(702, 350);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // role
            // 
            role.AutoSize = true;
            role.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            role.Location = new Point(117, 67);
            role.Name = "role";
            role.Size = new Size(63, 26);
            role.TabIndex = 2;
            role.Text = "Роль";
            role.Click += role_Click;
            // 
            // name
            // 
            name.AutoSize = true;
            name.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            name.Location = new Point(298, 70);
            name.Name = "name";
            name.Size = new Size(71, 26);
            name.TabIndex = 3;
            name.Text = "ФИО";
            // 
            // poisklabel
            // 
            poisklabel.AutoSize = true;
            poisklabel.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            poisklabel.Location = new Point(708, 75);
            poisklabel.Name = "poisklabel";
            poisklabel.Size = new Size(61, 21);
            poisklabel.TabIndex = 4;
            poisklabel.Text = "Поиск";
            // 
            // postavshikLabel
            // 
            postavshikLabel.AutoSize = true;
            postavshikLabel.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            postavshikLabel.Location = new Point(708, 125);
            postavshikLabel.Name = "postavshikLabel";
            postavshikLabel.Size = new Size(100, 21);
            postavshikLabel.TabIndex = 5;
            postavshikLabel.Text = "Поставщик";
            // 
            // tovar
            // 
            tovar.BackColor = Color.MediumSpringGreen;
            tovar.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            tovar.Location = new Point(708, 199);
            tovar.Name = "tovar";
            tovar.Size = new Size(143, 23);
            tovar.TabIndex = 7;
            tovar.Text = "Товар";
            tovar.UseVisualStyleBackColor = false;
            // 
            // tovarupdate
            // 
            tovarupdate.BackColor = Color.MediumSpringGreen;
            tovarupdate.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            tovarupdate.Location = new Point(708, 228);
            tovarupdate.Name = "tovarupdate";
            tovarupdate.Size = new Size(143, 47);
            tovarupdate.TabIndex = 8;
            tovarupdate.Text = "Добавление товара";
            tovarupdate.UseVisualStyleBackColor = false;
            // 
            // order
            // 
            order.BackColor = Color.MediumSpringGreen;
            order.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            order.Location = new Point(708, 281);
            order.Name = "order";
            order.Size = new Size(143, 23);
            order.TabIndex = 9;
            order.Text = "Заказ";
            order.UseVisualStyleBackColor = false;
            order.MouseClick += order_MouseClick;
            // 
            // orderupdate
            // 
            orderupdate.BackColor = Color.MediumSpringGreen;
            orderupdate.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            orderupdate.Location = new Point(708, 310);
            orderupdate.Name = "orderupdate";
            orderupdate.Size = new Size(143, 47);
            orderupdate.TabIndex = 10;
            orderupdate.Text = "Добваление товара";
            orderupdate.UseVisualStyleBackColor = false;
            // 
            // escape
            // 
            escape.BackColor = Color.MediumSpringGreen;
            escape.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            escape.Location = new Point(711, 380);
            escape.Name = "escape";
            escape.Size = new Size(140, 58);
            escape.TabIndex = 11;
            escape.Text = "Назад";
            escape.UseVisualStyleBackColor = false;
            escape.Click += escape_Click;
            // 
            // poiskTextBox
            // 
            poiskTextBox.Location = new Point(708, 99);
            poiskTextBox.Name = "poiskTextBox";
            poiskTextBox.Size = new Size(140, 23);
            poiskTextBox.TabIndex = 12;
            // 
            // comboBoxpostavshik
            // 
            comboBoxpostavshik.FormattingEnabled = true;
            comboBoxpostavshik.Items.AddRange(new object[] { "Все поставщики", "Kari", "Обувь для всех" });
            comboBoxpostavshik.Location = new Point(711, 149);
            comboBoxpostavshik.Name = "comboBoxpostavshik";
            comboBoxpostavshik.Size = new Size(137, 23);
            comboBoxpostavshik.TabIndex = 13;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(856, 450);
            Controls.Add(comboBoxpostavshik);
            Controls.Add(poiskTextBox);
            Controls.Add(escape);
            Controls.Add(orderupdate);
            Controls.Add(order);
            Controls.Add(tovarupdate);
            Controls.Add(tovar);
            Controls.Add(postavshikLabel);
            Controls.Add(poisklabel);
            Controls.Add(name);
            Controls.Add(role);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(pictureBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MainForm";
            Text = "ООО \"Обувь\"";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label role;
        private Label name;
        private Label poisklabel;
        private Label postavshikLabel;
        private Button tovar;
        private Button tovarupdate;
        private Button order;
        private Button orderupdate;
        private Button escape;
        private TextBox poiskTextBox;
        private ComboBox comboBoxpostavshik;
    }
}