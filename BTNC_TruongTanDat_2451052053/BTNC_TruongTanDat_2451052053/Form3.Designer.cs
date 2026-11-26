namespace BTNC_TruongTanDat_2451052053
{
    partial class Form3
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdoKhac = new System.Windows.Forms.RadioButton();
            this.rdoKhacNhau = new System.Windows.Forms.RadioButton();
            this.rdoGanh = new System.Windows.Forms.RadioButton();
            this.rdoBangNhau = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.lblDiem = new System.Windows.Forms.Label();
            this.lblSo1 = new System.Windows.Forms.Label();
            this.lblSo2 = new System.Windows.Forms.Label();
            this.lblSo3 = new System.Windows.Forms.Label();
            this.btnSo1 = new System.Windows.Forms.Button();
            this.btnSo2 = new System.Windows.Forms.Button();
            this.btnSo3 = new System.Windows.Forms.Button();
            this.btnTiepTuc = new System.Windows.Forms.Button();
            this.timerQuaySo = new System.Windows.Forms.Timer(this.components);
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(800, 85);
            this.label1.TabIndex = 0;
            this.label1.Text = "CHƯƠNG TRÌNH QUAY SỐ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.groupBox1.Controls.Add(this.rdoKhac);
            this.groupBox1.Controls.Add(this.rdoKhacNhau);
            this.groupBox1.Controls.Add(this.rdoGanh);
            this.groupBox1.Controls.Add(this.rdoBangNhau);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.groupBox1.ForeColor = System.Drawing.Color.Black;
            this.groupBox1.Location = new System.Drawing.Point(8, 106);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(600, 129);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Chọn đáp án";
            // 
            // rdoKhac
            // 
            this.rdoKhac.AutoSize = true;
            this.rdoKhac.ForeColor = System.Drawing.Color.Blue;
            this.rdoKhac.Location = new System.Drawing.Point(314, 75);
            this.rdoKhac.Name = "rdoKhac";
            this.rdoKhac.Size = new System.Drawing.Size(79, 29);
            this.rdoKhac.TabIndex = 0;
            this.rdoKhac.TabStop = true;
            this.rdoKhac.Text = "Khác";
            this.rdoKhac.UseVisualStyleBackColor = true;
            // 
            // rdoKhacNhau
            // 
            this.rdoKhacNhau.AutoSize = true;
            this.rdoKhacNhau.ForeColor = System.Drawing.Color.Blue;
            this.rdoKhacNhau.Location = new System.Drawing.Point(50, 75);
            this.rdoKhacNhau.Name = "rdoKhacNhau";
            this.rdoKhacNhau.Size = new System.Drawing.Size(166, 29);
            this.rdoKhacNhau.TabIndex = 0;
            this.rdoKhacNhau.TabStop = true;
            this.rdoKhacNhau.Text = "3 số khác nhau";
            this.rdoKhacNhau.UseVisualStyleBackColor = true;
            // 
            // rdoGanh
            // 
            this.rdoGanh.AutoSize = true;
            this.rdoGanh.ForeColor = System.Drawing.Color.Blue;
            this.rdoGanh.Location = new System.Drawing.Point(314, 40);
            this.rdoGanh.Name = "rdoGanh";
            this.rdoGanh.Size = new System.Drawing.Size(119, 29);
            this.rdoGanh.TabIndex = 0;
            this.rdoGanh.TabStop = true;
            this.rdoGanh.Text = "3 số gánh";
            this.rdoGanh.UseVisualStyleBackColor = true;
            // 
            // rdoBangNhau
            // 
            this.rdoBangNhau.AutoSize = true;
            this.rdoBangNhau.ForeColor = System.Drawing.Color.Blue;
            this.rdoBangNhau.Location = new System.Drawing.Point(50, 40);
            this.rdoBangNhau.Name = "rdoBangNhau";
            this.rdoBangNhau.Size = new System.Drawing.Size(168, 29);
            this.rdoBangNhau.TabIndex = 0;
            this.rdoBangNhau.TabStop = true;
            this.rdoBangNhau.Text = "3 số bằng nhau";
            this.rdoBangNhau.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(653, 106);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 38);
            this.label2.TabIndex = 2;
            this.label2.Text = "Điểm";
            // 
            // lblDiem
            // 
            this.lblDiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblDiem.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblDiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblDiem.ForeColor = System.Drawing.Color.Blue;
            this.lblDiem.Location = new System.Drawing.Point(659, 174);
            this.lblDiem.Name = "lblDiem";
            this.lblDiem.Size = new System.Drawing.Size(111, 61);
            this.lblDiem.TabIndex = 2;
            this.lblDiem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSo1
            // 
            this.lblSo1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lblSo1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblSo1.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblSo1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.lblSo1.Location = new System.Drawing.Point(87, 254);
            this.lblSo1.Name = "lblSo1";
            this.lblSo1.Size = new System.Drawing.Size(156, 143);
            this.lblSo1.TabIndex = 2;
            this.lblSo1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSo2
            // 
            this.lblSo2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lblSo2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblSo2.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblSo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.lblSo2.Location = new System.Drawing.Point(339, 254);
            this.lblSo2.Name = "lblSo2";
            this.lblSo2.Size = new System.Drawing.Size(156, 143);
            this.lblSo2.TabIndex = 2;
            this.lblSo2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSo3
            // 
            this.lblSo3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lblSo3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblSo3.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblSo3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.lblSo3.Location = new System.Drawing.Point(557, 254);
            this.lblSo3.Name = "lblSo3";
            this.lblSo3.Size = new System.Drawing.Size(156, 143);
            this.lblSo3.TabIndex = 2;
            this.lblSo3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSo1
            // 
            this.btnSo1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnSo1.Location = new System.Drawing.Point(127, 445);
            this.btnSo1.Name = "btnSo1";
            this.btnSo1.Size = new System.Drawing.Size(104, 40);
            this.btnSo1.TabIndex = 3;
            this.btnSo1.Text = "Số 1";
            this.btnSo1.UseVisualStyleBackColor = true;
            this.btnSo1.Click += new System.EventHandler(this.btnSo1_Click);
            // 
            // btnSo2
            // 
            this.btnSo2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnSo2.Location = new System.Drawing.Point(273, 445);
            this.btnSo2.Name = "btnSo2";
            this.btnSo2.Size = new System.Drawing.Size(104, 40);
            this.btnSo2.TabIndex = 3;
            this.btnSo2.Text = "Số 2";
            this.btnSo2.UseVisualStyleBackColor = true;
            this.btnSo2.Click += new System.EventHandler(this.btnSo2_Click);
            // 
            // btnSo3
            // 
            this.btnSo3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnSo3.Location = new System.Drawing.Point(424, 445);
            this.btnSo3.Name = "btnSo3";
            this.btnSo3.Size = new System.Drawing.Size(104, 40);
            this.btnSo3.TabIndex = 3;
            this.btnSo3.Text = "Số 3";
            this.btnSo3.UseVisualStyleBackColor = true;
            this.btnSo3.Click += new System.EventHandler(this.btnSo3_Click);
            // 
            // btnTiepTuc
            // 
            this.btnTiepTuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnTiepTuc.Location = new System.Drawing.Point(570, 445);
            this.btnTiepTuc.Name = "btnTiepTuc";
            this.btnTiepTuc.Size = new System.Drawing.Size(104, 40);
            this.btnTiepTuc.TabIndex = 3;
            this.btnTiepTuc.Text = "Tiếp tục";
            this.btnTiepTuc.UseVisualStyleBackColor = true;
            this.btnTiepTuc.Click += new System.EventHandler(this.btnTiepTuc_Click);
            // 
            // timerQuaySo
            // 
            this.timerQuaySo.Tick += new System.EventHandler(this.timerQuaySo_Tick);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(800, 522);
            this.Controls.Add(this.btnTiepTuc);
            this.Controls.Add(this.btnSo3);
            this.Controls.Add(this.btnSo2);
            this.Controls.Add(this.btnSo1);
            this.Controls.Add(this.lblDiem);
            this.Controls.Add(this.lblSo3);
            this.Controls.Add(this.lblSo2);
            this.Controls.Add(this.lblSo1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "Form3";
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblDiem;
        private System.Windows.Forms.RadioButton rdoBangNhau;
        private System.Windows.Forms.RadioButton rdoKhac;
        private System.Windows.Forms.RadioButton rdoKhacNhau;
        private System.Windows.Forms.RadioButton rdoGanh;
        private System.Windows.Forms.Label lblSo1;
        private System.Windows.Forms.Label lblSo2;
        private System.Windows.Forms.Label lblSo3;
        private System.Windows.Forms.Button btnSo1;
        private System.Windows.Forms.Button btnSo2;
        private System.Windows.Forms.Button btnSo3;
        private System.Windows.Forms.Button btnTiepTuc;
        private System.Windows.Forms.Timer timerQuaySo;
    }
}