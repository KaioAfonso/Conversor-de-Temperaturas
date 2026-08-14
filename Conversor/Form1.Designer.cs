namespace Conversor
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.celciuis = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCelcio = new System.Windows.Forms.TextBox();
            this.RespCelToFahrenheit = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.RespCelToKelvin = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtFah = new System.Windows.Forms.TextBox();
            this.fahrents = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.respFahToCelsius = new System.Windows.Forms.TextBox();
            this.respFahToKelvin = new System.Windows.Forms.TextBox();
            this.respKelToFahrenheits = new System.Windows.Forms.TextBox();
            this.respKelToCelsius = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.Kels = new System.Windows.Forms.Button();
            this.txtKels = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // celciuis
            // 
            this.celciuis.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.celciuis.Location = new System.Drawing.Point(73, 214);
            this.celciuis.Name = "celciuis";
            this.celciuis.Size = new System.Drawing.Size(152, 33);
            this.celciuis.TabIndex = 0;
            this.celciuis.Text = "Converter";
            this.celciuis.UseVisualStyleBackColor = true;
            this.celciuis.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(111, 126);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Celsius";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtCelcio
            // 
            this.txtCelcio.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtCelcio.Location = new System.Drawing.Point(62, 163);
            this.txtCelcio.Multiline = true;
            this.txtCelcio.Name = "txtCelcio";
            this.txtCelcio.Size = new System.Drawing.Size(174, 31);
            this.txtCelcio.TabIndex = 2;
            this.txtCelcio.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCelcio.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // RespCelToFahrenheit
            // 
            this.RespCelToFahrenheit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.RespCelToFahrenheit.Location = new System.Drawing.Point(46, 307);
            this.RespCelToFahrenheit.Multiline = true;
            this.RespCelToFahrenheit.Name = "RespCelToFahrenheit";
            this.RespCelToFahrenheit.Size = new System.Drawing.Size(99, 33);
            this.RespCelToFahrenheit.TabIndex = 3;
            this.RespCelToFahrenheit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(49, 285);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "Fahrenheit";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(180, 285);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 20);
            this.label3.TabIndex = 5;
            this.label3.Text = "Kelvin";
            // 
            // RespCelToKelvin
            // 
            this.RespCelToKelvin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.RespCelToKelvin.Location = new System.Drawing.Point(160, 307);
            this.RespCelToKelvin.Multiline = true;
            this.RespCelToKelvin.Name = "RespCelToKelvin";
            this.RespCelToKelvin.Size = new System.Drawing.Size(99, 33);
            this.RespCelToKelvin.TabIndex = 6;
            this.RespCelToKelvin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(348, 126);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(96, 20);
            this.label4.TabIndex = 7;
            this.label4.Text = "Fahrenheit";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(626, 126);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 20);
            this.label5.TabIndex = 8;
            this.label5.Text = "Kelvin";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // txtFah
            // 
            this.txtFah.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtFah.Location = new System.Drawing.Point(309, 163);
            this.txtFah.Multiline = true;
            this.txtFah.Name = "txtFah";
            this.txtFah.Size = new System.Drawing.Size(174, 31);
            this.txtFah.TabIndex = 9;
            this.txtFah.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // fahrents
            // 
            this.fahrents.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.fahrents.Location = new System.Drawing.Point(320, 214);
            this.fahrents.Name = "fahrents";
            this.fahrents.Size = new System.Drawing.Size(152, 33);
            this.fahrents.TabIndex = 10;
            this.fahrents.Text = "Converter";
            this.fahrents.UseVisualStyleBackColor = true;
            this.fahrents.Click += new System.EventHandler(this.button2_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(305, 285);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 20);
            this.label6.TabIndex = 11;
            this.label6.Text = "Celsius";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(439, 285);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(56, 20);
            this.label7.TabIndex = 12;
            this.label7.Text = "Kelvin";
            // 
            // respFahToCelsius
            // 
            this.respFahToCelsius.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.respFahToCelsius.Location = new System.Drawing.Point(294, 307);
            this.respFahToCelsius.Multiline = true;
            this.respFahToCelsius.Name = "respFahToCelsius";
            this.respFahToCelsius.Size = new System.Drawing.Size(100, 33);
            this.respFahToCelsius.TabIndex = 13;
            this.respFahToCelsius.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // respFahToKelvin
            // 
            this.respFahToKelvin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.respFahToKelvin.Location = new System.Drawing.Point(416, 308);
            this.respFahToKelvin.Multiline = true;
            this.respFahToKelvin.Name = "respFahToKelvin";
            this.respFahToKelvin.Size = new System.Drawing.Size(100, 31);
            this.respFahToKelvin.TabIndex = 14;
            this.respFahToKelvin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // respKelToFahrenheits
            // 
            this.respKelToFahrenheits.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.respKelToFahrenheits.Location = new System.Drawing.Point(674, 308);
            this.respKelToFahrenheits.Multiline = true;
            this.respKelToFahrenheits.Name = "respKelToFahrenheits";
            this.respKelToFahrenheits.Size = new System.Drawing.Size(100, 31);
            this.respKelToFahrenheits.TabIndex = 20;
            this.respKelToFahrenheits.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // respKelToCelsius
            // 
            this.respKelToCelsius.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.respKelToCelsius.Location = new System.Drawing.Point(552, 307);
            this.respKelToCelsius.Multiline = true;
            this.respKelToCelsius.Name = "respKelToCelsius";
            this.respKelToCelsius.Size = new System.Drawing.Size(100, 33);
            this.respKelToCelsius.TabIndex = 19;
            this.respKelToCelsius.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(679, 285);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(96, 20);
            this.label8.TabIndex = 18;
            this.label8.Text = "Fahrenheit";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label9.Location = new System.Drawing.Point(563, 285);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(67, 20);
            this.label9.TabIndex = 17;
            this.label9.Text = "Celsius";
            // 
            // Kels
            // 
            this.Kels.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.Kels.Location = new System.Drawing.Point(578, 214);
            this.Kels.Name = "Kels";
            this.Kels.Size = new System.Drawing.Size(152, 33);
            this.Kels.TabIndex = 16;
            this.Kels.Text = "Converter";
            this.Kels.UseVisualStyleBackColor = true;
            this.Kels.Click += new System.EventHandler(this.button3_Click);
            // 
            // txtKels
            // 
            this.txtKels.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtKels.Location = new System.Drawing.Point(567, 163);
            this.txtKels.Multiline = true;
            this.txtKels.Name = "txtKels";
            this.txtKels.Size = new System.Drawing.Size(174, 31);
            this.txtKels.TabIndex = 15;
            this.txtKels.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Geometr706 BlkCn BT", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label10.Location = new System.Drawing.Point(191, 44);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(418, 45);
            this.label10.TabIndex = 21;
            this.label10.Text = "Conversor de temperaturas";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(827, 440);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.respKelToFahrenheits);
            this.Controls.Add(this.respKelToCelsius);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.Kels);
            this.Controls.Add(this.txtKels);
            this.Controls.Add(this.respFahToKelvin);
            this.Controls.Add(this.respFahToCelsius);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.fahrents);
            this.Controls.Add(this.txtFah);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.RespCelToKelvin);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.RespCelToFahrenheit);
            this.Controls.Add(this.txtCelcio);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.celciuis);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button celciuis;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCelcio;
        private System.Windows.Forms.TextBox RespCelToFahrenheit;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox RespCelToKelvin;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtFah;
        private System.Windows.Forms.Button fahrents;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox respFahToCelsius;
        private System.Windows.Forms.TextBox respFahToKelvin;
        private System.Windows.Forms.TextBox respKelToFahrenheits;
        private System.Windows.Forms.TextBox respKelToCelsius;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button Kels;
        private System.Windows.Forms.TextBox txtKels;
        private System.Windows.Forms.Label label10;
    }
}

