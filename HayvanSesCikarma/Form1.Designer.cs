namespace HayvanSesCikarma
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbHayvan = new System.Windows.Forms.ComboBox();
            this.btnSesCikar = new System.Windows.Forms.Button();
            this.txtSes = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(121, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(532, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "HAYVAN SES ÇIKARMA UYGULAMASI";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 111);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(166, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Hayvanı Seçiniz";
            // 
            // cmbHayvan
            // 
            this.cmbHayvan.FormattingEnabled = true;
            this.cmbHayvan.Items.AddRange(new object[] {
            "Kopek",
            "Inek",
            "Kedi",
            "Ordek"});
            this.cmbHayvan.Location = new System.Drawing.Point(234, 103);
            this.cmbHayvan.Name = "cmbHayvan";
            this.cmbHayvan.Size = new System.Drawing.Size(121, 33);
            this.cmbHayvan.TabIndex = 2;
            // 
            // btnSesCikar
            // 
            this.btnSesCikar.Location = new System.Drawing.Point(234, 203);
            this.btnSesCikar.Name = "btnSesCikar";
            this.btnSesCikar.Size = new System.Drawing.Size(121, 44);
            this.btnSesCikar.TabIndex = 3;
            this.btnSesCikar.Text = "Ses Çıkar";
            this.btnSesCikar.UseVisualStyleBackColor = true;
            this.btnSesCikar.Click += new System.EventHandler(this.btnSesCikar_Click);
            // 
            // txtSes
            // 
            this.txtSes.Location = new System.Drawing.Point(17, 307);
            this.txtSes.Multiline = true;
            this.txtSes.Name = "txtSes";
            this.txtSes.Size = new System.Drawing.Size(338, 102);
            this.txtSes.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtSes);
            this.Controls.Add(this.btnSesCikar);
            this.Controls.Add(this.cmbHayvan);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbHayvan;
        private System.Windows.Forms.Button btnSesCikar;
        private System.Windows.Forms.TextBox txtSes;
    }
}

