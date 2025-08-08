namespace sinemaotomasyon
{
    partial class salonekle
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
            this.salonadilabel = new System.Windows.Forms.Label();
            this.salonaditextbox = new System.Windows.Forms.TextBox();
            this.saloneklebuton = new System.Windows.Forms.Button();
            this.salonıdlabel = new System.Windows.Forms.Label();
            this.salonıdtextbox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // salonadilabel
            // 
            this.salonadilabel.AutoSize = true;
            this.salonadilabel.Font = new System.Drawing.Font("Sitka Display", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.salonadilabel.Location = new System.Drawing.Point(219, 138);
            this.salonadilabel.Name = "salonadilabel";
            this.salonadilabel.Size = new System.Drawing.Size(131, 35);
            this.salonadilabel.TabIndex = 0;
            this.salonadilabel.Text = "SALON ADI";
            this.salonadilabel.Click += new System.EventHandler(this.salonadilabel_Click);
            // 
            // salonaditextbox
            // 
            this.salonaditextbox.Font = new System.Drawing.Font("Sitka Banner", 14.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.salonaditextbox.Location = new System.Drawing.Point(400, 138);
            this.salonaditextbox.Name = "salonaditextbox";
            this.salonaditextbox.Size = new System.Drawing.Size(134, 37);
            this.salonaditextbox.TabIndex = 1;
            this.salonaditextbox.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // saloneklebuton
            // 
            this.saloneklebuton.Font = new System.Drawing.Font("Sitka Banner", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.saloneklebuton.Location = new System.Drawing.Point(330, 203);
            this.saloneklebuton.Name = "saloneklebuton";
            this.saloneklebuton.Size = new System.Drawing.Size(89, 51);
            this.saloneklebuton.TabIndex = 2;
            this.saloneklebuton.Text = "EKLE";
            this.saloneklebuton.UseVisualStyleBackColor = true;
            this.saloneklebuton.Click += new System.EventHandler(this.saloneklebuton_Click);
            // 
            // salonıdlabel
            // 
            this.salonıdlabel.AutoSize = true;
            this.salonıdlabel.Font = new System.Drawing.Font("Sitka Banner", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.salonıdlabel.Location = new System.Drawing.Point(241, 82);
            this.salonıdlabel.Name = "salonıdlabel";
            this.salonıdlabel.Size = new System.Drawing.Size(113, 35);
            this.salonıdlabel.TabIndex = 3;
            this.salonıdlabel.Text = "SALON ID";
            // 
            // salonıdtextbox
            // 
            this.salonıdtextbox.Font = new System.Drawing.Font("Sitka Banner", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.salonıdtextbox.Location = new System.Drawing.Point(400, 79);
            this.salonıdtextbox.Name = "salonıdtextbox";
            this.salonıdtextbox.Size = new System.Drawing.Size(134, 36);
            this.salonıdtextbox.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Sitka Banner", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(351, 282);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 35);
            this.label1.TabIndex = 5;
            // 
            // salonekle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::sinemaotomasyon.Properties.Resources.Cinema_movie_theatre_with_yellow_seats_rows_and_a_black_backgrou1;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.salonıdtextbox);
            this.Controls.Add(this.salonıdlabel);
            this.Controls.Add(this.saloneklebuton);
            this.Controls.Add(this.salonaditextbox);
            this.Controls.Add(this.salonadilabel);
            this.Name = "salonekle";
            this.Text = "salonekle";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.salonekle_FormClosing);
            this.Load += new System.EventHandler(this.salonekle_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label salonadilabel;
        private System.Windows.Forms.TextBox salonaditextbox;
        private System.Windows.Forms.Button saloneklebuton;
        private System.Windows.Forms.Label salonıdlabel;
        private System.Windows.Forms.TextBox salonıdtextbox;
        private System.Windows.Forms.Label label1;
    }
}