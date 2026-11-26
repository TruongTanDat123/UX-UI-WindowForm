namespace BTTL_Chuong6_2451052053_TruongTanDat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lvwFiles = new System.Windows.Forms.ListView();
            this.FileName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Size = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.LastAccess = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grView = new System.Windows.Forms.GroupBox();
            this.rdoTile = new System.Windows.Forms.RadioButton();
            this.rdoDetails = new System.Windows.Forms.RadioButton();
            this.rdoList = new System.Windows.Forms.RadioButton();
            this.rdoSmallIcon = new System.Windows.Forms.RadioButton();
            this.rdoLargeIcon = new System.Windows.Forms.RadioButton();
            this.cboDrives = new System.Windows.Forms.ComboBox();
            this.lblPath = new System.Windows.Forms.Label();
            this.imgLarge = new System.Windows.Forms.ImageList(this.components);
            this.imgSmall = new System.Windows.Forms.ImageList(this.components);
            this.grView.SuspendLayout();
            this.SuspendLayout();
            // 
            // lvwFiles
            // 
            this.lvwFiles.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.FileName,
            this.Size,
            this.LastAccess});
            this.lvwFiles.FullRowSelect = true;
            this.lvwFiles.HideSelection = false;
            this.lvwFiles.LargeImageList = this.imgLarge;
            this.lvwFiles.Location = new System.Drawing.Point(12, 65);
            this.lvwFiles.Name = "lvwFiles";
            this.lvwFiles.Size = new System.Drawing.Size(624, 373);
            this.lvwFiles.SmallImageList = this.imgSmall;
            this.lvwFiles.TabIndex = 0;
            this.lvwFiles.UseCompatibleStateImageBehavior = false;
            this.lvwFiles.View = System.Windows.Forms.View.Details;
            this.lvwFiles.SelectedIndexChanged += new System.EventHandler(this.lvwFiles_SelectedIndexChanged);
            // 
            // FileName
            // 
            this.FileName.Text = "FileName";
            this.FileName.Width = 235;
            // 
            // Size
            // 
            this.Size.Text = "Size";
            this.Size.Width = 86;
            // 
            // LastAccess
            // 
            this.LastAccess.Text = "Last Accessed";
            this.LastAccess.Width = 500;
            // 
            // grView
            // 
            this.grView.Controls.Add(this.rdoTile);
            this.grView.Controls.Add(this.rdoDetails);
            this.grView.Controls.Add(this.rdoList);
            this.grView.Controls.Add(this.rdoSmallIcon);
            this.grView.Controls.Add(this.rdoLargeIcon);
            this.grView.Location = new System.Drawing.Point(642, 65);
            this.grView.Name = "grView";
            this.grView.Size = new System.Drawing.Size(146, 259);
            this.grView.TabIndex = 1;
            this.grView.TabStop = false;
            this.grView.Text = "View Mode";
            // 
            // rdoTile
            // 
            this.rdoTile.AutoSize = true;
            this.rdoTile.Location = new System.Drawing.Point(6, 212);
            this.rdoTile.Name = "rdoTile";
            this.rdoTile.Size = new System.Drawing.Size(54, 20);
            this.rdoTile.TabIndex = 0;
            this.rdoTile.TabStop = true;
            this.rdoTile.Text = "Title";
            this.rdoTile.UseVisualStyleBackColor = true;
            // 
            // rdoDetails
            // 
            this.rdoDetails.AutoSize = true;
            this.rdoDetails.Location = new System.Drawing.Point(6, 167);
            this.rdoDetails.Name = "rdoDetails";
            this.rdoDetails.Size = new System.Drawing.Size(70, 20);
            this.rdoDetails.TabIndex = 0;
            this.rdoDetails.TabStop = true;
            this.rdoDetails.Text = "Details";
            this.rdoDetails.UseVisualStyleBackColor = true;
            // 
            // rdoList
            // 
            this.rdoList.AutoSize = true;
            this.rdoList.Location = new System.Drawing.Point(6, 120);
            this.rdoList.Name = "rdoList";
            this.rdoList.Size = new System.Drawing.Size(48, 20);
            this.rdoList.TabIndex = 0;
            this.rdoList.TabStop = true;
            this.rdoList.Text = "List";
            this.rdoList.UseVisualStyleBackColor = true;
            // 
            // rdoSmallIcon
            // 
            this.rdoSmallIcon.AutoSize = true;
            this.rdoSmallIcon.Location = new System.Drawing.Point(6, 76);
            this.rdoSmallIcon.Name = "rdoSmallIcon";
            this.rdoSmallIcon.Size = new System.Drawing.Size(87, 20);
            this.rdoSmallIcon.TabIndex = 0;
            this.rdoSmallIcon.TabStop = true;
            this.rdoSmallIcon.Text = "SmallIcon";
            this.rdoSmallIcon.UseVisualStyleBackColor = true;
            // 
            // rdoLargeIcon
            // 
            this.rdoLargeIcon.AutoSize = true;
            this.rdoLargeIcon.Location = new System.Drawing.Point(6, 34);
            this.rdoLargeIcon.Name = "rdoLargeIcon";
            this.rdoLargeIcon.Size = new System.Drawing.Size(88, 20);
            this.rdoLargeIcon.TabIndex = 0;
            this.rdoLargeIcon.TabStop = true;
            this.rdoLargeIcon.Text = "LargeIcon";
            this.rdoLargeIcon.UseVisualStyleBackColor = true;
            // 
            // cboDrives
            // 
            this.cboDrives.FormattingEnabled = true;
            this.cboDrives.Items.AddRange(new object[] {
            "D:\\",
            "C:\\"});
            this.cboDrives.Location = new System.Drawing.Point(12, 22);
            this.cboDrives.Name = "cboDrives";
            this.cboDrives.Size = new System.Drawing.Size(276, 24);
            this.cboDrives.TabIndex = 2;
            this.cboDrives.SelectedIndexChanged += new System.EventHandler(this.cboDrives_SelectedIndexChanged);
            // 
            // lblPath
            // 
            this.lblPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblPath.Location = new System.Drawing.Point(332, 22);
            this.lblPath.Name = "lblPath";
            this.lblPath.Size = new System.Drawing.Size(100, 23);
            this.lblPath.TabIndex = 3;
            this.lblPath.Text = "D:.";
            // 
            // imgLarge
            // 
            this.imgLarge.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imgLarge.ImageStream")));
            this.imgLarge.TransparentColor = System.Drawing.Color.Transparent;
            this.imgLarge.Images.SetKeyName(0, "images.png");
            this.imgLarge.Images.SetKeyName(1, "tải xuống.png");
            // 
            // imgSmall
            // 
            this.imgSmall.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imgSmall.ImageStream")));
            this.imgSmall.TransparentColor = System.Drawing.Color.Transparent;
            this.imgSmall.Images.SetKeyName(0, "folderc.png");
            this.imgSmall.Images.SetKeyName(1, "openfolder.png");
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblPath);
            this.Controls.Add(this.cboDrives);
            this.Controls.Add(this.grView);
            this.Controls.Add(this.lvwFiles);
            this.Name = "Form1";
            this.Text = "ListView";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grView.ResumeLayout(false);
            this.grView.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView lvwFiles;
        private System.Windows.Forms.GroupBox grView;
        private System.Windows.Forms.RadioButton rdoTile;
        private System.Windows.Forms.RadioButton rdoDetails;
        private System.Windows.Forms.RadioButton rdoList;
        private System.Windows.Forms.RadioButton rdoSmallIcon;
        private System.Windows.Forms.RadioButton rdoLargeIcon;
        private System.Windows.Forms.ComboBox cboDrives;
        private System.Windows.Forms.Label lblPath;
        private System.Windows.Forms.ImageList imgLarge;
        private System.Windows.Forms.ColumnHeader FileName;
        private System.Windows.Forms.ColumnHeader Size;
        private System.Windows.Forms.ColumnHeader LastAccess;
        private System.Windows.Forms.ImageList imgSmall;
    }
}

