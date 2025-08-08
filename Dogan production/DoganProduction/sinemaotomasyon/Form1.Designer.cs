namespace sinemaotomasyon
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.kullaniciadilabel = new System.Windows.Forms.Label();
            this.parolalabel = new System.Windows.Forms.Label();
            this.kullaniciaditextbox = new System.Windows.Forms.TextBox();
            this.parolatextbox = new System.Windows.Forms.TextBox();
            this.girisbuton = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.DimGray;
            this.label1.Font = new System.Drawing.Font("Georgia", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(522, 369);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 35);
            this.label1.TabIndex = 2;
            // 
            // kullaniciadilabel
            // 
            this.kullaniciadilabel.AutoSize = true;
            this.kullaniciadilabel.BackColor = System.Drawing.Color.White;
            this.kullaniciadilabel.Font = new System.Drawing.Font("Sitka Banner", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kullaniciadilabel.ForeColor = System.Drawing.Color.Black;
            this.kullaniciadilabel.Location = new System.Drawing.Point(522, 449);
            this.kullaniciadilabel.Name = "kullaniciadilabel";
            this.kullaniciadilabel.Size = new System.Drawing.Size(140, 35);
            this.kullaniciadilabel.TabIndex = 4;
            this.kullaniciadilabel.Text = "Kullanıcı Adı";
            this.kullaniciadilabel.Click += new System.EventHandler(this.kullaniciadilabel_Click);
            // 
            // parolalabel
            // 
            this.parolalabel.AutoSize = true;
            this.parolalabel.BackColor = System.Drawing.Color.White;
            this.parolalabel.Font = new System.Drawing.Font("Sitka Banner", 14.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.parolalabel.ForeColor = System.Drawing.Color.Black;
            this.parolalabel.Location = new System.Drawing.Point(578, 495);
            this.parolalabel.Name = "parolalabel";
            this.parolalabel.Size = new System.Drawing.Size(77, 35);
            this.parolalabel.TabIndex = 5;
            this.parolalabel.Text = "Parola";
            // 
            // kullaniciaditextbox
            // 
            this.kullaniciaditextbox.Font = new System.Drawing.Font("Sitka Banner", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kullaniciaditextbox.Location = new System.Drawing.Point(681, 449);
            this.kullaniciaditextbox.Name = "kullaniciaditextbox";
            this.kullaniciaditextbox.Size = new System.Drawing.Size(159, 33);
            this.kullaniciaditextbox.TabIndex = 6;
            // 
            // parolatextbox
            // 
            this.parolatextbox.Font = new System.Drawing.Font("Sitka Banner", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.parolatextbox.Location = new System.Drawing.Point(681, 497);
            this.parolatextbox.Name = "parolatextbox";
            this.parolatextbox.PasswordChar = '*';
            this.parolatextbox.Size = new System.Drawing.Size(159, 33);
            this.parolatextbox.TabIndex = 7;
            this.parolatextbox.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // girisbuton
            // 
            this.girisbuton.Font = new System.Drawing.Font("Sitka Banner", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.girisbuton.ForeColor = System.Drawing.Color.Black;
            this.girisbuton.Location = new System.Drawing.Point(528, 560);
            this.girisbuton.Name = "girisbuton";
            this.girisbuton.Size = new System.Drawing.Size(139, 79);
            this.girisbuton.TabIndex = 8;
            this.girisbuton.Text = "YÖNETİCİ GİRİŞ";
            this.girisbuton.UseVisualStyleBackColor = true;
            this.girisbuton.Click += new System.EventHandler(this.girisbuton_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::sinemaotomasyon.Properties.Resources.xx;
            this.pictureBox1.Location = new System.Drawing.Point(-9, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1388, 795);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click_1);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Sitka Banner", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(716, 560);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(145, 79);
            this.button1.TabIndex = 9;
            this.button1.Text = "PERSONEL GİRİŞ";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // Form1
            // 
            this.AcceptButton = this.girisbuton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1382, 793);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.girisbuton);
            this.Controls.Add(this.parolatextbox);
            this.Controls.Add(this.kullaniciaditextbox);
            this.Controls.Add(this.parolalabel);
            this.Controls.Add(this.kullaniciadilabel);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label kullaniciadilabel;
        private System.Windows.Forms.Label parolalabel;
        private System.Windows.Forms.TextBox kullaniciaditextbox;
        private System.Windows.Forms.TextBox parolatextbox;
        private System.Windows.Forms.Button girisbuton;
        private System.Windows.Forms.Button button1;
    }
}

