namespace shoes4
{
    partial class OrderUpdateForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrderUpdateForm));
            panel1 = new Panel();
            date_delivery = new Label();
            articule = new Label();
            status = new Label();
            pvz = new Label();
            date_order = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Chartreuse;
            panel1.Controls.Add(date_order);
            panel1.Controls.Add(pvz);
            panel1.Controls.Add(status);
            panel1.Controls.Add(articule);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(339, 113);
            panel1.TabIndex = 0;
            // 
            // date_delivery
            // 
            date_delivery.Location = new Point(345, 0);
            date_delivery.Name = "date_delivery";
            date_delivery.Size = new Size(131, 113);
            date_delivery.TabIndex = 0;
            date_delivery.Text = "Дата доставки";
            date_delivery.TextAlign = ContentAlignment.MiddleCenter;
            date_delivery.Click += label1_Click;
            // 
            // articule
            // 
            articule.AutoSize = true;
            articule.Location = new Point(3, 6);
            articule.Name = "articule";
            articule.Size = new Size(89, 15);
            articule.TabIndex = 0;
            articule.Text = "Артикул товара";
            // 
            // status
            // 
            status.AutoSize = true;
            status.Location = new Point(3, 31);
            status.Name = "status";
            status.Size = new Size(76, 15);
            status.TabIndex = 1;
            status.Text = "Статус заказа";
            // 
            // pvz
            // 
            pvz.AutoSize = true;
            pvz.Location = new Point(3, 60);
            pvz.Name = "pvz";
            pvz.Size = new Size(117, 15);
            pvz.TabIndex = 2;
            pvz.Text = "Адрес пункта выдачи";
            // 
            // date_order
            // 
            date_order.AutoSize = true;
            date_order.Location = new Point(3, 89);
            date_order.Name = "date_order";
            date_order.Size = new Size(67, 15);
            date_order.TabIndex = 3;
            date_order.Text = "Дата  заказа";
            // 
            // OrderUpdateForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(486, 116);
            Controls.Add(date_delivery);
            Controls.Add(panel1);
            Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "OrderUpdateForm";
            Text = "ООО \"Обувь\"";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label date_order;
        private Label pvz;
        private Label status;
        private Label articule;
        private Label date_delivery;
    }
}