namespace shoes4
{
    partial class Autorization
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Autorization));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            parol = new TextBox();
            login = new TextBox();
            vxod_guest = new Button();
            vxod = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(91, 9);
            label1.Name = "label1";
            label1.Size = new Size(171, 32);
            label1.TabIndex = 0;
            label1.Text = "Авторизация";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(91, 60);
            label2.Name = "label2";
            label2.Size = new Size(52, 19);
            label2.TabIndex = 1;
            label2.Text = "Логин";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(91, 114);
            label3.Name = "label3";
            label3.Size = new Size(58, 19);
            label3.TabIndex = 2;
            label3.Text = "Пароль";
            // 
            // parol
            // 
            parol.Location = new Point(91, 149);
            parol.Name = "parol";
            parol.Size = new Size(171, 23);
            parol.TabIndex = 3;
            // 
            // login
            // 
            login.Location = new Point(91, 82);
            login.Name = "login";
            login.Size = new Size(171, 23);
            login.TabIndex = 4;
            // 
            // vxod_guest
            // 
            vxod_guest.BackColor = Color.MediumSpringGreen;
            vxod_guest.Location = new Point(91, 251);
            vxod_guest.Name = "vxod_guest";
            vxod_guest.Size = new Size(171, 23);
            vxod_guest.TabIndex = 5;
            vxod_guest.Text = "Войти как гость";
            vxod_guest.UseVisualStyleBackColor = false;
            vxod_guest.MouseClick += vxod_guest_click;
            // 
            // vxod
            // 
            vxod.BackColor = Color.MediumSpringGreen;
            vxod.Location = new Point(91, 211);
            vxod.Name = "vxod";
            vxod.Size = new Size(171, 23);
            vxod.TabIndex = 6;
            vxod.Text = "Вход";
            vxod.UseVisualStyleBackColor = false;
            vxod.MouseClick += vxod_click;
            // 
            // Autorization
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(388, 311);
            Controls.Add(vxod);
            Controls.Add(vxod_guest);
            Controls.Add(login);
            Controls.Add(parol);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Autorization";
            Text = "ООО \"Обувь\"";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox parol;
        private TextBox login;
        private Button vxod_guest;
        private Button vxod;
    }
}