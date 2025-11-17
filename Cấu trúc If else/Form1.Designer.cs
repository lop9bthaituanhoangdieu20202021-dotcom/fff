namespace Cấu_trúc_If_else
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
            this.lbnhap = new System.Windows.Forms.Label();
            this.txtdiem = new System.Windows.Forms.TextBox();
            this.btnxeploai = new System.Windows.Forms.Button();
            this.lblketqua = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbnhap
            // 
            this.lbnhap.AutoSize = true;
            this.lbnhap.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lbnhap.Location = new System.Drawing.Point(41, 81);
            this.lbnhap.Name = "lbnhap";
            this.lbnhap.Size = new System.Drawing.Size(160, 20);
            this.lbnhap.TabIndex = 0;
            this.lbnhap.Text = "Nhập điểm trung bình";
            this.lbnhap.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtdiem
            // 
            this.txtdiem.Location = new System.Drawing.Point(217, 80);
            this.txtdiem.Name = "txtdiem";
            this.txtdiem.Size = new System.Drawing.Size(77, 20);
            this.txtdiem.TabIndex = 1;
            // 
            // btnxeploai
            // 
            this.btnxeploai.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnxeploai.Location = new System.Drawing.Point(207, 181);
            this.btnxeploai.Name = "btnxeploai";
            this.btnxeploai.Size = new System.Drawing.Size(87, 44);
            this.btnxeploai.TabIndex = 2;
            this.btnxeploai.Text = "Xếp Loại";
            this.btnxeploai.UseVisualStyleBackColor = true;
            this.btnxeploai.Click += new System.EventHandler(this.btnxeploai_Click);
            // 
            // lblketqua
            // 
            this.lblketqua.AutoSize = true;
            this.lblketqua.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblketqua.Location = new System.Drawing.Point(203, 285);
            this.lblketqua.Name = "lblketqua";
            this.lblketqua.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblketqua.Size = new System.Drawing.Size(101, 25);
            this.lblketqua.TabIndex = 3;
            this.lblketqua.Text = "Kết Quả : ";
            this.lblketqua.Click += new System.EventHandler(this.lblketqua_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(547, 422);
            this.Controls.Add(this.lblketqua);
            this.Controls.Add(this.btnxeploai);
            this.Controls.Add(this.txtdiem);
            this.Controls.Add(this.lbnhap);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbnhap;
        private System.Windows.Forms.TextBox txtdiem;
        private System.Windows.Forms.Button btnxeploai;
        private System.Windows.Forms.Label lblketqua;
    }
}

