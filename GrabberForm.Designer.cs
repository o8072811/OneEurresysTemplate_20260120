
namespace OneEuresysTemplate
{
    partial class GrabberForm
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
      this.combo_GrabberList = new System.Windows.Forms.ComboBox();
      this.btn_OK = new System.Windows.Forms.Button();
      this.label2 = new System.Windows.Forms.Label();
      this.lbl_Camfile = new System.Windows.Forms.Label();
      this.btn_SelectCamfile = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(45, 66);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(64, 13);
      this.label1.TabIndex = 0;
      this.label1.Text = "Grabber List";
      // 
      // combo_GrabberList
      // 
      this.combo_GrabberList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.combo_GrabberList.FormattingEnabled = true;
      this.combo_GrabberList.Location = new System.Drawing.Point(162, 63);
      this.combo_GrabberList.Name = "combo_GrabberList";
      this.combo_GrabberList.Size = new System.Drawing.Size(277, 21);
      this.combo_GrabberList.TabIndex = 1;
      // 
      // btn_OK
      // 
      this.btn_OK.Location = new System.Drawing.Point(491, 159);
      this.btn_OK.Name = "btn_OK";
      this.btn_OK.Size = new System.Drawing.Size(75, 25);
      this.btn_OK.TabIndex = 0;
      this.btn_OK.Text = "OK";
      this.btn_OK.UseVisualStyleBackColor = true;
      this.btn_OK.Click += new System.EventHandler(this.btn_OK_Click);
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point(45, 114);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(47, 13);
      this.label2.TabIndex = 3;
      this.label2.Text = "Cam File";
      // 
      // lbl_Camfile
      // 
      this.lbl_Camfile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.lbl_Camfile.Location = new System.Drawing.Point(160, 114);
      this.lbl_Camfile.Name = "lbl_Camfile";
      this.lbl_Camfile.Size = new System.Drawing.Size(279, 23);
      this.lbl_Camfile.TabIndex = 4;
      this.lbl_Camfile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // btn_SelectCamfile
      // 
      this.btn_SelectCamfile.Location = new System.Drawing.Point(445, 113);
      this.btn_SelectCamfile.Name = "btn_SelectCamfile";
      this.btn_SelectCamfile.Size = new System.Drawing.Size(37, 25);
      this.btn_SelectCamfile.TabIndex = 5;
      this.btn_SelectCamfile.Text = "...";
      this.btn_SelectCamfile.UseVisualStyleBackColor = true;
      this.btn_SelectCamfile.Click += new System.EventHandler(this.btn_SelectCamfile_Click);
      // 
      // GrabberForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(578, 197);
      this.Controls.Add(this.btn_SelectCamfile);
      this.Controls.Add(this.lbl_Camfile);
      this.Controls.Add(this.label2);
      this.Controls.Add(this.btn_OK);
      this.Controls.Add(this.combo_GrabberList);
      this.Controls.Add(this.label1);
      this.Name = "GrabberForm";
      this.ShowIcon = false;
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "GrabberForm";
      this.Load += new System.EventHandler(this.GrabberForm_Load);
      this.ResumeLayout(false);
      this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox combo_GrabberList;
        private System.Windows.Forms.Button btn_OK;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl_Camfile;
        private System.Windows.Forms.Button btn_SelectCamfile;
    }
}