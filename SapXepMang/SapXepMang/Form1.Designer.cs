namespace SapXepMang
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.txtSoPT = new System.Windows.Forms.TextBox();
            this.txtSoMangKhoiTao = new System.Windows.Forms.TextBox();
            this.txtSoMangTang = new System.Windows.Forms.TextBox();
            this.txtSoMangGiam = new System.Windows.Forms.TextBox();
            this.txtSoMangDao = new System.Windows.Forms.TextBox();
            this.txtSoMangChanLe = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(139, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Số phần tử: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(25, 111);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(177, 29);
            this.label2.TabIndex = 0;
            this.label2.Text = "Mảng ban đầu: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(25, 185);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(137, 29);
            this.label3.TabIndex = 0;
            this.label3.Text = "Mảng tăng: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(25, 263);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(144, 29);
            this.label4.TabIndex = 0;
            this.label4.Text = "Mảng giảm: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(25, 329);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(132, 29);
            this.label5.TabIndex = 0;
            this.label5.Text = "Mảng đảo: ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(25, 400);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(285, 29);
            this.label6.TabIndex = 0;
            this.label6.Text = "Mảng chẵn tăng, lẻ giảm: ";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.button1.Location = new System.Drawing.Point(378, 28);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(279, 43);
            this.button1.TabIndex = 1;
            this.button1.Text = "Tạo mảng ngẫu nhiên";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.button2.Location = new System.Drawing.Point(663, 28);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(177, 43);
            this.button2.TabIndex = 1;
            this.button2.Text = "Sắp xếp";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // txtSoPT
            // 
            this.txtSoPT.Location = new System.Drawing.Point(192, 32);
            this.txtSoPT.Name = "txtSoPT";
            this.txtSoPT.Size = new System.Drawing.Size(100, 34);
            this.txtSoPT.TabIndex = 2;
            // 
            // txtSoMangKhoiTao
            // 
            this.txtSoMangKhoiTao.Location = new System.Drawing.Point(338, 111);
            this.txtSoMangKhoiTao.Name = "txtSoMangKhoiTao";
            this.txtSoMangKhoiTao.Size = new System.Drawing.Size(502, 34);
            this.txtSoMangKhoiTao.TabIndex = 3;
            // 
            // txtSoMangTang
            // 
            this.txtSoMangTang.Location = new System.Drawing.Point(338, 180);
            this.txtSoMangTang.Name = "txtSoMangTang";
            this.txtSoMangTang.Size = new System.Drawing.Size(502, 34);
            this.txtSoMangTang.TabIndex = 3;
            // 
            // txtSoMangGiam
            // 
            this.txtSoMangGiam.Location = new System.Drawing.Point(338, 258);
            this.txtSoMangGiam.Name = "txtSoMangGiam";
            this.txtSoMangGiam.Size = new System.Drawing.Size(502, 34);
            this.txtSoMangGiam.TabIndex = 3;
            // 
            // txtSoMangDao
            // 
            this.txtSoMangDao.Location = new System.Drawing.Point(338, 324);
            this.txtSoMangDao.Name = "txtSoMangDao";
            this.txtSoMangDao.Size = new System.Drawing.Size(502, 34);
            this.txtSoMangDao.TabIndex = 3;
            // 
            // txtSoMangChanLe
            // 
            this.txtSoMangChanLe.Location = new System.Drawing.Point(338, 397);
            this.txtSoMangChanLe.Name = "txtSoMangChanLe";
            this.txtSoMangChanLe.Size = new System.Drawing.Size(502, 34);
            this.txtSoMangChanLe.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(894, 493);
            this.Controls.Add(this.txtSoMangChanLe);
            this.Controls.Add(this.txtSoMangDao);
            this.Controls.Add(this.txtSoMangGiam);
            this.Controls.Add(this.txtSoMangTang);
            this.Controls.Add(this.txtSoMangKhoiTao);
            this.Controls.Add(this.txtSoPT);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mảng đảo: ";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox txtSoPT;
        private System.Windows.Forms.TextBox txtSoMangKhoiTao;
        private System.Windows.Forms.TextBox txtSoMangTang;
        private System.Windows.Forms.TextBox txtSoMangGiam;
        private System.Windows.Forms.TextBox txtSoMangDao;
        private System.Windows.Forms.TextBox txtSoMangChanLe;
    }
}

