namespace BTTL_Chuong4_2451052053_TruongTanDat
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
            this.lbName = new System.Windows.Forms.Label();
            this.picSo1 = new System.Windows.Forms.PictureBox();
            this.picSo2 = new System.Windows.Forms.PictureBox();
            this.picSo3 = new System.Windows.Forms.PictureBox();
            this.lbResult = new System.Windows.Forms.Label();
            this.btPlay = new System.Windows.Forms.Button();
            this.btClose = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.picSo1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSo2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSo3)).BeginInit();
            this.SuspendLayout();
            // 
            // lbName
            // 
            this.lbName.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lbName.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lbName.Location = new System.Drawing.Point(91, 26);
            this.lbName.Name = "lbName";
            this.lbName.Size = new System.Drawing.Size(620, 38);
            this.lbName.TabIndex = 0;
            this.lbName.Text = "2451052053_TruongTanDat";
            this.lbName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picSo1
            // 
            this.picSo1.Location = new System.Drawing.Point(55, 90);
            this.picSo1.Name = "picSo1";
            this.picSo1.Size = new System.Drawing.Size(189, 202);
            this.picSo1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSo1.TabIndex = 1;
            this.picSo1.TabStop = false;
            // 
            // picSo2
            // 
            this.picSo2.Location = new System.Drawing.Point(302, 90);
            this.picSo2.Name = "picSo2";
            this.picSo2.Size = new System.Drawing.Size(189, 202);
            this.picSo2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSo2.TabIndex = 1;
            this.picSo2.TabStop = false;
            // 
            // picSo3
            // 
            this.picSo3.Location = new System.Drawing.Point(557, 90);
            this.picSo3.Name = "picSo3";
            this.picSo3.Size = new System.Drawing.Size(189, 202);
            this.picSo3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSo3.TabIndex = 1;
            this.picSo3.TabStop = false;
            // 
            // lbResult
            // 
            this.lbResult.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lbResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lbResult.Location = new System.Drawing.Point(302, 331);
            this.lbResult.Name = "lbResult";
            this.lbResult.Size = new System.Drawing.Size(186, 38);
            this.lbResult.TabIndex = 0;
            this.lbResult.Text = "0";
            this.lbResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btPlay
            // 
            this.btPlay.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btPlay.Location = new System.Drawing.Point(189, 386);
            this.btPlay.Name = "btPlay";
            this.btPlay.Size = new System.Drawing.Size(148, 52);
            this.btPlay.TabIndex = 2;
            this.btPlay.Text = "Quay số";
            this.btPlay.UseVisualStyleBackColor = true;
            this.btPlay.Click += new System.EventHandler(this.btPlay_Click);
            // 
            // btClose
            // 
            this.btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btClose.Location = new System.Drawing.Point(427, 386);
            this.btClose.Name = "btClose";
            this.btClose.Size = new System.Drawing.Size(148, 52);
            this.btClose.TabIndex = 2;
            this.btClose.Text = "Đóng";
            this.btClose.UseVisualStyleBackColor = true;
            this.btClose.Click += new System.EventHandler(this.btDong_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btClose);
            this.Controls.Add(this.btPlay);
            this.Controls.Add(this.picSo3);
            this.Controls.Add(this.picSo2);
            this.Controls.Add(this.picSo1);
            this.Controls.Add(this.lbResult);
            this.Controls.Add(this.lbName);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picSo1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSo2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSo3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbName;
        private System.Windows.Forms.PictureBox picSo1;
        private System.Windows.Forms.PictureBox picSo2;
        private System.Windows.Forms.PictureBox picSo3;
        private System.Windows.Forms.Label lbResult;
        private System.Windows.Forms.Button btPlay;
        private System.Windows.Forms.Button btClose;
        private System.Windows.Forms.Timer timer1;
    }
}

