namespace StringProcess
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
            this.lbTieuDe = new System.Windows.Forms.Label();
            this.lbC1 = new System.Windows.Forms.Label();
            this.lbC2 = new System.Windows.Forms.Label();
            this.lbC3 = new System.Windows.Forms.Label();
            this.txtS1 = new System.Windows.Forms.TextBox();
            this.txtS2 = new System.Windows.Forms.TextBox();
            this.txtS3 = new System.Windows.Forms.TextBox();
            this.btThayThe = new System.Windows.Forms.Button();
            this.btXoa = new System.Windows.Forms.Button();
            this.btDaoTu = new System.Windows.Forms.Button();
            this.btChuanHoa = new System.Windows.Forms.Button();
            this.btKhoiPhuc = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtViTriChen = new System.Windows.Forms.TextBox();
            this.btChen = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSoKyTu = new System.Windows.Forms.TextBox();
            this.txtChonViTri = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btLayChuoiCon = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbTieuDe
            // 
            this.lbTieuDe.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lbTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lbTieuDe.Name = "lbTieuDe";
            this.lbTieuDe.Size = new System.Drawing.Size(872, 83);
            this.lbTieuDe.TabIndex = 0;
            this.lbTieuDe.Text = "Chương trình minh họa xử lý chuỗi";
            this.lbTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbTieuDe.Click += new System.EventHandler(this.lbTieuDe_Click);
            // 
            // lbC1
            // 
            this.lbC1.AutoSize = true;
            this.lbC1.Location = new System.Drawing.Point(22, 109);
            this.lbC1.Name = "lbC1";
            this.lbC1.Size = new System.Drawing.Size(126, 32);
            this.lbC1.TabIndex = 1;
            this.lbC1.Text = "Chuỗi s1";
            // 
            // lbC2
            // 
            this.lbC2.AutoSize = true;
            this.lbC2.Location = new System.Drawing.Point(22, 162);
            this.lbC2.Name = "lbC2";
            this.lbC2.Size = new System.Drawing.Size(126, 32);
            this.lbC2.TabIndex = 1;
            this.lbC2.Text = "Chuỗi s2";
            // 
            // lbC3
            // 
            this.lbC3.AutoSize = true;
            this.lbC3.Location = new System.Drawing.Point(445, 159);
            this.lbC3.Name = "lbC3";
            this.lbC3.Size = new System.Drawing.Size(126, 32);
            this.lbC3.TabIndex = 1;
            this.lbC3.Text = "Chuỗi s3";
            this.lbC3.Click += new System.EventHandler(this.lbC3_Click);
            // 
            // txtS1
            // 
            this.txtS1.Location = new System.Drawing.Point(154, 106);
            this.txtS1.Name = "txtS1";
            this.txtS1.Size = new System.Drawing.Size(706, 38);
            this.txtS1.TabIndex = 2;
            this.txtS1.Text = "Khoa Công Nghệ Thông Tin, Trường Đại Học Mở TPHCM";
            this.txtS1.TextChanged += new System.EventHandler(this.txtS1_TextChanged);
            // 
            // txtS2
            // 
            this.txtS2.Location = new System.Drawing.Point(154, 156);
            this.txtS2.Name = "txtS2";
            this.txtS2.Size = new System.Drawing.Size(244, 38);
            this.txtS2.TabIndex = 3;
            // 
            // txtS3
            // 
            this.txtS3.Location = new System.Drawing.Point(577, 150);
            this.txtS3.Name = "txtS3";
            this.txtS3.Size = new System.Drawing.Size(244, 38);
            this.txtS3.TabIndex = 3;
            // 
            // btThayThe
            // 
            this.btThayThe.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btThayThe.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btThayThe.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btThayThe.Location = new System.Drawing.Point(451, 223);
            this.btThayThe.Name = "btThayThe";
            this.btThayThe.Size = new System.Drawing.Size(202, 39);
            this.btThayThe.TabIndex = 4;
            this.btThayThe.Text = "Thay thế s2 bằng s3";
            this.btThayThe.UseVisualStyleBackColor = false;
            this.btThayThe.Click += new System.EventHandler(this.button1_Click);
            // 
            // btXoa
            // 
            this.btXoa.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btXoa.Location = new System.Drawing.Point(451, 278);
            this.btXoa.Name = "btXoa";
            this.btXoa.Size = new System.Drawing.Size(202, 39);
            this.btXoa.TabIndex = 4;
            this.btXoa.Text = "Xóa s2 trong s1";
            this.btXoa.UseVisualStyleBackColor = false;
            this.btXoa.Click += new System.EventHandler(this.btXoa_Click);
            // 
            // btDaoTu
            // 
            this.btDaoTu.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btDaoTu.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDaoTu.Location = new System.Drawing.Point(685, 223);
            this.btDaoTu.Name = "btDaoTu";
            this.btDaoTu.Size = new System.Drawing.Size(189, 39);
            this.btDaoTu.TabIndex = 4;
            this.btDaoTu.Text = "Đảo từ trong s1";
            this.btDaoTu.UseVisualStyleBackColor = false;
            this.btDaoTu.Click += new System.EventHandler(this.btDaoTu_Click);
            // 
            // btChuanHoa
            // 
            this.btChuanHoa.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btChuanHoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btChuanHoa.Location = new System.Drawing.Point(685, 278);
            this.btChuanHoa.Name = "btChuanHoa";
            this.btChuanHoa.Size = new System.Drawing.Size(189, 39);
            this.btChuanHoa.TabIndex = 4;
            this.btChuanHoa.Text = "Chuẩn hóa chuỗi";
            this.btChuanHoa.UseVisualStyleBackColor = false;
            this.btChuanHoa.Click += new System.EventHandler(this.btChuanHoa_Click);
            // 
            // btKhoiPhuc
            // 
            this.btKhoiPhuc.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btKhoiPhuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btKhoiPhuc.Location = new System.Drawing.Point(698, 375);
            this.btKhoiPhuc.Name = "btKhoiPhuc";
            this.btKhoiPhuc.Size = new System.Drawing.Size(162, 39);
            this.btKhoiPhuc.TabIndex = 4;
            this.btKhoiPhuc.Text = "Khôi phục";
            this.btKhoiPhuc.UseVisualStyleBackColor = false;
            this.btKhoiPhuc.Click += new System.EventHandler(this.btKhoiPhuc_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtViTriChen);
            this.groupBox1.Controls.Add(this.btChen);
            this.groupBox1.Location = new System.Drawing.Point(28, 220);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(355, 97);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Chèn chuỗi s2 vào s1";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Vị trí chèn";
            // 
            // txtViTriChen
            // 
            this.txtViTriChen.Location = new System.Drawing.Point(152, 41);
            this.txtViTriChen.Name = "txtViTriChen";
            this.txtViTriChen.Size = new System.Drawing.Size(109, 38);
            this.txtViTriChen.TabIndex = 3;
            // 
            // btChen
            // 
            this.btChen.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btChen.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btChen.Location = new System.Drawing.Point(267, 41);
            this.btChen.Name = "btChen";
            this.btChen.Size = new System.Drawing.Size(82, 39);
            this.btChen.TabIndex = 4;
            this.btChen.Text = "Chèn";
            this.btChen.UseVisualStyleBackColor = false;
            this.btChen.Click += new System.EventHandler(this.btChen_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.txtSoKyTu);
            this.groupBox2.Controls.Add(this.txtChonViTri);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.btLayChuoiCon);
            this.groupBox2.Location = new System.Drawing.Point(28, 339);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(648, 97);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Lấy chuỗi con trong s1";
            this.groupBox2.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(225, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 25);
            this.label3.TabIndex = 0;
            this.label3.Text = "Số ký tự: ";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // txtSoKyTu
            // 
            this.txtSoKyTu.Location = new System.Drawing.Point(325, 37);
            this.txtSoKyTu.Name = "txtSoKyTu";
            this.txtSoKyTu.Size = new System.Drawing.Size(109, 38);
            this.txtSoKyTu.TabIndex = 3;
            this.txtSoKyTu.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // txtChonViTri
            // 
            this.txtChonViTri.Location = new System.Drawing.Point(108, 37);
            this.txtChonViTri.Name = "txtChonViTri";
            this.txtChonViTri.Size = new System.Drawing.Size(109, 38);
            this.txtChonViTri.TabIndex = 3;
            this.txtChonViTri.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(17, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 32);
            this.label2.TabIndex = 0;
            this.label2.Text = "Từ vị trí: ";
            // 
            // btLayChuoiCon
            // 
            this.btLayChuoiCon.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btLayChuoiCon.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btLayChuoiCon.Location = new System.Drawing.Point(472, 36);
            this.btLayChuoiCon.Name = "btLayChuoiCon";
            this.btLayChuoiCon.Size = new System.Drawing.Size(149, 39);
            this.btLayChuoiCon.TabIndex = 4;
            this.btLayChuoiCon.Text = "Lấy chuỗi con";
            this.btLayChuoiCon.UseVisualStyleBackColor = false;
            this.btLayChuoiCon.Click += new System.EventHandler(this.btLayChuoiCon_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(872, 448);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btKhoiPhuc);
            this.Controls.Add(this.btChuanHoa);
            this.Controls.Add(this.btDaoTu);
            this.Controls.Add(this.btXoa);
            this.Controls.Add(this.btThayThe);
            this.Controls.Add(this.txtS3);
            this.Controls.Add(this.txtS2);
            this.Controls.Add(this.txtS1);
            this.Controls.Add(this.lbC3);
            this.Controls.Add(this.lbC2);
            this.Controls.Add(this.lbC1);
            this.Controls.Add(this.lbTieuDe);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(6);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Xử lý chuỗi";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbTieuDe;
        private System.Windows.Forms.Label lbC1;
        private System.Windows.Forms.Label lbC2;
        private System.Windows.Forms.Label lbC3;
        private System.Windows.Forms.TextBox txtS1;
        private System.Windows.Forms.TextBox txtS2;
        private System.Windows.Forms.TextBox txtS3;
        private System.Windows.Forms.Button btThayThe;
        private System.Windows.Forms.Button btXoa;
        private System.Windows.Forms.Button btDaoTu;
        private System.Windows.Forms.Button btChuanHoa;
        private System.Windows.Forms.Button btKhoiPhuc;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtViTriChen;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btChen;
        private System.Windows.Forms.TextBox txtChonViTri;
        private System.Windows.Forms.TextBox txtSoKyTu;
        private System.Windows.Forms.Button btLayChuoiCon;
    }
}

