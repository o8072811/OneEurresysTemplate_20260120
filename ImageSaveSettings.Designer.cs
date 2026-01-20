
namespace OneEuresysTemplate
{
   partial class ImageSaveSettings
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
         if (disposing && ( components != null ))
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
         this.btnDrawCompression = new System.Windows.Forms.Label();
         this.cmbDrawCompressionFormat = new System.Windows.Forms.ComboBox();
         this.nudImageNum = new System.Windows.Forms.NumericUpDown();
         this.label1 = new System.Windows.Forms.Label();
         this.lblSavePath = new System.Windows.Forms.Label();
         this.btnOriCompression = new System.Windows.Forms.Label();
         this.btnOK = new System.Windows.Forms.Button();
         this.cmbOriCompressionFormat = new System.Windows.Forms.ComboBox();
         this.btnSelectFolder = new System.Windows.Forms.Button();
         this.txtSavingFolder = new System.Windows.Forms.TextBox();
         this.chkSaveImgOK = new System.Windows.Forms.CheckBox();
         this.ckbIsSaveManuImg = new System.Windows.Forms.CheckBox();
         ((System.ComponentModel.ISupportInitialize)(this.nudImageNum)).BeginInit();
         this.SuspendLayout();
         // 
         // btnDrawCompression
         // 
         this.btnDrawCompression.AutoSize = true;
         this.btnDrawCompression.Location = new System.Drawing.Point(15, 111);
         this.btnDrawCompression.Name = "btnDrawCompression";
         this.btnDrawCompression.Size = new System.Drawing.Size(77, 12);
         this.btnDrawCompression.TabIndex = 19;
         this.btnDrawCompression.Text = "繪圖壓縮格式";
         // 
         // cmbDrawCompressionFormat
         // 
         this.cmbDrawCompressionFormat.FormattingEnabled = true;
         this.cmbDrawCompressionFormat.Items.AddRange(new object[] {
            "bmp",
            "jpeg 100",
            "jpeg 80",
            "jpeg 60",
            "jpeg 40",
            "jpeg 20"});
         this.cmbDrawCompressionFormat.Location = new System.Drawing.Point(98, 108);
         this.cmbDrawCompressionFormat.Name = "cmbDrawCompressionFormat";
         this.cmbDrawCompressionFormat.Size = new System.Drawing.Size(267, 20);
         this.cmbDrawCompressionFormat.TabIndex = 18;
         // 
         // nudImageNum
         // 
         this.nudImageNum.Location = new System.Drawing.Point(98, 134);
         this.nudImageNum.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
         this.nudImageNum.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
         this.nudImageNum.Name = "nudImageNum";
         this.nudImageNum.Size = new System.Drawing.Size(97, 22);
         this.nudImageNum.TabIndex = 17;
         this.nudImageNum.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
         // 
         // label1
         // 
         this.label1.AutoSize = true;
         this.label1.Location = new System.Drawing.Point(28, 137);
         this.label1.Name = "label1";
         this.label1.Size = new System.Drawing.Size(53, 12);
         this.label1.TabIndex = 16;
         this.label1.Text = "存圖張數";
         // 
         // lblSavePath
         // 
         this.lblSavePath.AutoSize = true;
         this.lblSavePath.Location = new System.Drawing.Point(28, 48);
         this.lblSavePath.Name = "lblSavePath";
         this.lblSavePath.Size = new System.Drawing.Size(53, 12);
         this.lblSavePath.TabIndex = 15;
         this.lblSavePath.Text = "存檔路徑";
         // 
         // btnOriCompression
         // 
         this.btnOriCompression.AutoSize = true;
         this.btnOriCompression.Location = new System.Drawing.Point(15, 85);
         this.btnOriCompression.Name = "btnOriCompression";
         this.btnOriCompression.Size = new System.Drawing.Size(77, 12);
         this.btnOriCompression.TabIndex = 14;
         this.btnOriCompression.Text = "原圖壓縮格式";
         // 
         // btnOK
         // 
         this.btnOK.Location = new System.Drawing.Point(292, 134);
         this.btnOK.Name = "btnOK";
         this.btnOK.Size = new System.Drawing.Size(73, 22);
         this.btnOK.TabIndex = 13;
         this.btnOK.Text = "確定";
         this.btnOK.UseVisualStyleBackColor = true;
         this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
         // 
         // cmbOriCompressionFormat
         // 
         this.cmbOriCompressionFormat.FormattingEnabled = true;
         this.cmbOriCompressionFormat.Items.AddRange(new object[] {
            "bmp",
            "jpeg 100",
            "jpeg 80",
            "jpeg 60",
            "jpeg 40",
            "jpeg 20"});
         this.cmbOriCompressionFormat.Location = new System.Drawing.Point(98, 82);
         this.cmbOriCompressionFormat.Name = "cmbOriCompressionFormat";
         this.cmbOriCompressionFormat.Size = new System.Drawing.Size(267, 20);
         this.cmbOriCompressionFormat.TabIndex = 12;
         // 
         // btnSelectFolder
         // 
         this.btnSelectFolder.Location = new System.Drawing.Point(329, 43);
         this.btnSelectFolder.Name = "btnSelectFolder";
         this.btnSelectFolder.Size = new System.Drawing.Size(36, 22);
         this.btnSelectFolder.TabIndex = 11;
         this.btnSelectFolder.Text = "...";
         this.btnSelectFolder.UseVisualStyleBackColor = true;
         this.btnSelectFolder.Click += new System.EventHandler(this.btnSelectFolder_Click);
         // 
         // txtSavingFolder
         // 
         this.txtSavingFolder.Enabled = false;
         this.txtSavingFolder.Location = new System.Drawing.Point(98, 43);
         this.txtSavingFolder.Name = "txtSavingFolder";
         this.txtSavingFolder.ReadOnly = true;
         this.txtSavingFolder.Size = new System.Drawing.Size(225, 22);
         this.txtSavingFolder.TabIndex = 10;
         // 
         // chkSaveImgOK
         // 
         this.chkSaveImgOK.AutoSize = true;
         this.chkSaveImgOK.Location = new System.Drawing.Point(204, 138);
         this.chkSaveImgOK.Name = "chkSaveImgOK";
         this.chkSaveImgOK.Size = new System.Drawing.Size(82, 16);
         this.chkSaveImgOK.TabIndex = 20;
         this.chkSaveImgOK.Text = "存 OK 圖檔";
         this.chkSaveImgOK.UseVisualStyleBackColor = true;
         // 
         // ckbIsSaveManuImg
         // 
         this.ckbIsSaveManuImg.AutoSize = true;
         this.ckbIsSaveManuImg.Location = new System.Drawing.Point(317, 12);
         this.ckbIsSaveManuImg.Name = "ckbIsSaveManuImg";
         this.ckbIsSaveManuImg.Size = new System.Drawing.Size(48, 16);
         this.ckbIsSaveManuImg.TabIndex = 21;
         this.ckbIsSaveManuImg.Text = "啟用";
         this.ckbIsSaveManuImg.UseVisualStyleBackColor = true;
         // 
         // ImageSaveSettings
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.ClientSize = new System.Drawing.Size(387, 168);
         this.Controls.Add(this.ckbIsSaveManuImg);
         this.Controls.Add(this.chkSaveImgOK);
         this.Controls.Add(this.btnDrawCompression);
         this.Controls.Add(this.cmbDrawCompressionFormat);
         this.Controls.Add(this.nudImageNum);
         this.Controls.Add(this.label1);
         this.Controls.Add(this.lblSavePath);
         this.Controls.Add(this.btnOriCompression);
         this.Controls.Add(this.btnOK);
         this.Controls.Add(this.cmbOriCompressionFormat);
         this.Controls.Add(this.btnSelectFolder);
         this.Controls.Add(this.txtSavingFolder);
         this.Name = "ImageSaveSettings";
         this.Load += new System.EventHandler(this.ImageSaveSettings_Load);
         ((System.ComponentModel.ISupportInitialize)(this.nudImageNum)).EndInit();
         this.ResumeLayout(false);
         this.PerformLayout();

      }

      #endregion

      private System.Windows.Forms.Label btnDrawCompression;
      private System.Windows.Forms.ComboBox cmbDrawCompressionFormat;
      private System.Windows.Forms.NumericUpDown nudImageNum;
      private System.Windows.Forms.Label label1;
      private System.Windows.Forms.Label lblSavePath;
      private System.Windows.Forms.Label btnOriCompression;
      private System.Windows.Forms.Button btnOK;
      private System.Windows.Forms.ComboBox cmbOriCompressionFormat;
      private System.Windows.Forms.Button btnSelectFolder;
      private System.Windows.Forms.TextBox txtSavingFolder;
      private System.Windows.Forms.CheckBox chkSaveImgOK;
      private System.Windows.Forms.CheckBox ckbIsSaveManuImg;
   }
}