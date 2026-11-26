namespace BTTL_Chuong5_2451052053_TruongTanDat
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
            this.picBall = new System.Windows.Forms.PictureBox();
            this.pnlPaddle = new System.Windows.Forms.Panel();
            this.tmrGame = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.picBall)).BeginInit();
            this.SuspendLayout();
            // 
            // picBall
            // 
            this.picBall.Image = global::BTTL_Chuong5_2451052053_TruongTanDat.Properties.Resources.ball;
            this.picBall.Location = new System.Drawing.Point(292, 80);
            this.picBall.Name = "picBall";
            this.picBall.Size = new System.Drawing.Size(133, 121);
            this.picBall.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBall.TabIndex = 0;
            this.picBall.TabStop = false;
            // 
            // pnlPaddle
            // 
            this.pnlPaddle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlPaddle.Location = new System.Drawing.Point(276, 315);
            this.pnlPaddle.Name = "pnlPaddle";
            this.pnlPaddle.Size = new System.Drawing.Size(200, 22);
            this.pnlPaddle.TabIndex = 1;
            // 
            // tmrGame
            // 
            this.tmrGame.Interval = 20;
            this.tmrGame.Tick += new System.EventHandler(this.tmrGame_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlPaddle);
            this.Controls.Add(this.picBall);
            this.KeyPreview = true;
            this.Name = "Form1";
            this.Text = "Ball game";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseMove);
            ((System.ComponentModel.ISupportInitialize)(this.picBall)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox picBall;
        private System.Windows.Forms.Panel pnlPaddle;
        private System.Windows.Forms.Timer tmrGame;
    }
}

