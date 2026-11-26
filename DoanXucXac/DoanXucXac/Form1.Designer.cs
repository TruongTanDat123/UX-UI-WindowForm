namespace DoanXucXac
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
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.bt6 = new System.Windows.Forms.Button();
            this.bt5 = new System.Windows.Forms.Button();
            this.bt4 = new System.Windows.Forms.Button();
            this.bt3 = new System.Windows.Forms.Button();
            this.bt2 = new System.Windows.Forms.Button();
            this.bt1 = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lbLose = new System.Windows.Forms.Label();
            this.lbWin = new System.Windows.Forms.Label();
            this.lbCount = new System.Windows.Forms.Label();
            this.btPlay = new System.Windows.Forms.Button();
            this.btReset = new System.Windows.Forms.Button();
            this.listResult = new System.Windows.Forms.ListBox();
            this.picChoose = new System.Windows.Forms.PictureBox();
            this.picResult = new System.Windows.Forms.PictureBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picChoose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picResult)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.picChoose);
            this.groupBox1.Controls.Add(this.bt6);
            this.groupBox1.Controls.Add(this.bt5);
            this.groupBox1.Controls.Add(this.bt4);
            this.groupBox1.Controls.Add(this.bt3);
            this.groupBox1.Controls.Add(this.bt2);
            this.groupBox1.Controls.Add(this.bt1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(30, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(385, 161);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Đoán số";
            // 
            // bt6
            // 
            this.bt6.Location = new System.Drawing.Point(298, 116);
            this.bt6.Name = "bt6";
            this.bt6.Size = new System.Drawing.Size(48, 39);
            this.bt6.TabIndex = 0;
            this.bt6.Text = "6";
            this.toolTip1.SetToolTip(this.bt6, "Click 1 nút để đoán số");
            this.bt6.UseVisualStyleBackColor = true;
            this.bt6.Click += new System.EventHandler(this.bt1_Click);
            // 
            // bt5
            // 
            this.bt5.Location = new System.Drawing.Point(298, 71);
            this.bt5.Name = "bt5";
            this.bt5.Size = new System.Drawing.Size(48, 39);
            this.bt5.TabIndex = 0;
            this.bt5.Text = "5";
            this.toolTip1.SetToolTip(this.bt5, "Click 1 nút để đoán số");
            this.bt5.UseVisualStyleBackColor = true;
            this.bt5.Click += new System.EventHandler(this.bt1_Click);
            // 
            // bt4
            // 
            this.bt4.Location = new System.Drawing.Point(298, 21);
            this.bt4.Name = "bt4";
            this.bt4.Size = new System.Drawing.Size(48, 39);
            this.bt4.TabIndex = 0;
            this.bt4.Text = "4";
            this.toolTip1.SetToolTip(this.bt4, "Click 1 nút để đoán số");
            this.bt4.UseVisualStyleBackColor = true;
            this.bt4.Click += new System.EventHandler(this.bt1_Click);
            // 
            // bt3
            // 
            this.bt3.Location = new System.Drawing.Point(22, 116);
            this.bt3.Name = "bt3";
            this.bt3.Size = new System.Drawing.Size(48, 39);
            this.bt3.TabIndex = 0;
            this.bt3.Text = "3";
            this.toolTip1.SetToolTip(this.bt3, "Click 1 nút để đoán số");
            this.bt3.UseVisualStyleBackColor = true;
            this.bt3.Click += new System.EventHandler(this.bt1_Click);
            // 
            // bt2
            // 
            this.bt2.Location = new System.Drawing.Point(22, 71);
            this.bt2.Name = "bt2";
            this.bt2.Size = new System.Drawing.Size(48, 39);
            this.bt2.TabIndex = 0;
            this.bt2.Text = "2";
            this.toolTip1.SetToolTip(this.bt2, "Click 1 nút để đoán số");
            this.bt2.UseVisualStyleBackColor = true;
            this.bt2.Click += new System.EventHandler(this.bt1_Click);
            // 
            // bt1
            // 
            this.bt1.Location = new System.Drawing.Point(22, 21);
            this.bt1.Name = "bt1";
            this.bt1.Size = new System.Drawing.Size(48, 39);
            this.bt1.TabIndex = 0;
            this.bt1.Text = "1";
            this.toolTip1.SetToolTip(this.bt1, "Click 1 nút để đoán số");
            this.bt1.UseVisualStyleBackColor = true;
            this.bt1.Click += new System.EventHandler(this.bt1_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.picResult);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(30, 188);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(385, 122);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Quay số ngẫu nhiên";
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lbLose);
            this.groupBox3.Controls.Add(this.lbWin);
            this.groupBox3.Controls.Add(this.lbCount);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(30, 377);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(385, 106);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Thống kê";
            // 
            // lbLose
            // 
            this.lbLose.AutoSize = true;
            this.lbLose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbLose.ForeColor = System.Drawing.Color.Fuchsia;
            this.lbLose.Location = new System.Drawing.Point(25, 75);
            this.lbLose.Name = "lbLose";
            this.lbLose.Size = new System.Drawing.Size(53, 20);
            this.lbLose.TabIndex = 2;
            this.lbLose.Text = "label3";
            // 
            // lbWin
            // 
            this.lbWin.AutoSize = true;
            this.lbWin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbWin.ForeColor = System.Drawing.Color.Lime;
            this.lbWin.Location = new System.Drawing.Point(25, 48);
            this.lbWin.Name = "lbWin";
            this.lbWin.Size = new System.Drawing.Size(53, 20);
            this.lbWin.TabIndex = 1;
            this.lbWin.Text = "label2";
            this.lbWin.Click += new System.EventHandler(this.label2_Click);
            // 
            // lbCount
            // 
            this.lbCount.AllowDrop = true;
            this.lbCount.AutoSize = true;
            this.lbCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCount.ForeColor = System.Drawing.Color.Blue;
            this.lbCount.Location = new System.Drawing.Point(25, 23);
            this.lbCount.Name = "lbCount";
            this.lbCount.Size = new System.Drawing.Size(53, 20);
            this.lbCount.TabIndex = 0;
            this.lbCount.Text = "label1";
            this.lbCount.Click += new System.EventHandler(this.lbCount_Click);
            // 
            // btPlay
            // 
            this.btPlay.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btPlay.Location = new System.Drawing.Point(30, 316);
            this.btPlay.Name = "btPlay";
            this.btPlay.Size = new System.Drawing.Size(160, 43);
            this.btPlay.TabIndex = 1;
            this.btPlay.Text = "Quay số (Enter)";
            this.btPlay.UseVisualStyleBackColor = true;
            this.btPlay.Click += new System.EventHandler(this.btPlay_Click);
            // 
            // btReset
            // 
            this.btReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btReset.Location = new System.Drawing.Point(211, 316);
            this.btReset.Name = "btReset";
            this.btReset.Size = new System.Drawing.Size(128, 43);
            this.btReset.TabIndex = 1;
            this.btReset.Text = "Reset (ESC)";
            this.btReset.UseVisualStyleBackColor = true;
            // 
            // listResult
            // 
            this.listResult.FormattingEnabled = true;
            this.listResult.ItemHeight = 16;
            this.listResult.Location = new System.Drawing.Point(444, 12);
            this.listResult.Name = "listResult";
            this.listResult.Size = new System.Drawing.Size(425, 484);
            this.listResult.TabIndex = 2;
            this.listResult.Click += new System.EventHandler(this.bt1_Click);
            this.listResult.SelectedIndexChanged += new System.EventHandler(this.listResult_SelectedIndexChanged);
            // 
            // picChoose
            // 
            this.picChoose.Location = new System.Drawing.Point(128, 39);
            this.picChoose.Name = "picChoose";
            this.picChoose.Size = new System.Drawing.Size(128, 90);
            this.picChoose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picChoose.TabIndex = 1;
            this.picChoose.TabStop = false;
            this.picChoose.Click += new System.EventHandler(this.picChoose_Click);
            // 
            // picResult
            // 
            this.picResult.Location = new System.Drawing.Point(128, 21);
            this.picResult.Name = "picResult";
            this.picResult.Size = new System.Drawing.Size(128, 90);
            this.picResult.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picResult.TabIndex = 1;
            this.picResult.TabStop = false;
            // 
            // toolTip1
            // 
            this.toolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            this.toolTip1.ToolTipTitle = "Đoán số";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(890, 511);
            this.Controls.Add(this.listResult);
            this.Controls.Add(this.btReset);
            this.Controls.Add(this.btPlay);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đoán Xúc Xắc";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Click += new System.EventHandler(this.bt1_Click);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picChoose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picResult)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btPlay;
        private System.Windows.Forms.Button btReset;
        private System.Windows.Forms.ListBox listResult;
        private System.Windows.Forms.Button bt6;
        private System.Windows.Forms.Button bt5;
        private System.Windows.Forms.Button bt4;
        private System.Windows.Forms.Button bt3;
        private System.Windows.Forms.Button bt2;
        private System.Windows.Forms.Button bt1;
        private System.Windows.Forms.Label lbLose;
        private System.Windows.Forms.Label lbWin;
        private System.Windows.Forms.Label lbCount;
        private System.Windows.Forms.PictureBox picChoose;
        private System.Windows.Forms.PictureBox picResult;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}

