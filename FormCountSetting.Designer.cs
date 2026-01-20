
namespace OneEuresysTemplate
{
   partial class FormCountSetting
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
         this.btnOK = new System.Windows.Forms.Button();
         this.ckbAlignErrorNoCounter = new System.Windows.Forms.CheckBox();
         this.SuspendLayout();
         // 
         // btnOK
         // 
         this.btnOK.Location = new System.Drawing.Point(255, 59);
         this.btnOK.Name = "btnOK";
         this.btnOK.Size = new System.Drawing.Size(73, 22);
         this.btnOK.TabIndex = 14;
         this.btnOK.Text = "確定";
         this.btnOK.UseVisualStyleBackColor = true;
         this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
         // 
         // ckbAlignErrorNoCounter
         // 
         this.ckbAlignErrorNoCounter.AutoSize = true;
         this.ckbAlignErrorNoCounter.Location = new System.Drawing.Point(12, 22);
         this.ckbAlignErrorNoCounter.Name = "ckbAlignErrorNoCounter";
         this.ckbAlignErrorNoCounter.Size = new System.Drawing.Size(138, 16);
         this.ckbAlignErrorNoCounter.TabIndex = 16;
         this.ckbAlignErrorNoCounter.Text = "AlignError 不納入計數";
         this.ckbAlignErrorNoCounter.UseVisualStyleBackColor = true;
         // 
         // FormCountSetting
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.ClientSize = new System.Drawing.Size(340, 93);
         this.Controls.Add(this.ckbAlignErrorNoCounter);
         this.Controls.Add(this.btnOK);
         this.Name = "FormCountSetting";
         this.ResumeLayout(false);
         this.PerformLayout();

      }

      #endregion
      private System.Windows.Forms.Button btnOK;
      private System.Windows.Forms.CheckBox ckbAlignErrorNoCounter;
   }
}