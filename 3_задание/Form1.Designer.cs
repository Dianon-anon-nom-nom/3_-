namespace _3_задание
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelCelsius = new System.Windows.Forms.Label();
            this.textBoxCelsius = new System.Windows.Forms.TextBox();
            this.btnToFahrenheit = new System.Windows.Forms.Button();
            this.btnToKelvin = new System.Windows.Forms.Button();
            this.labelFarenheit = new System.Windows.Forms.Label();
            this.labelKelvin = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.labelTitle.Location = new System.Drawing.Point(253, 9);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(234, 24);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Конвертер температуры";
            // 
            // labelCelsius
            // 
            this.labelCelsius.AutoSize = true;
            this.labelCelsius.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.labelCelsius.Location = new System.Drawing.Point(111, 58);
            this.labelCelsius.Name = "labelCelsius";
            this.labelCelsius.Size = new System.Drawing.Size(200, 20);
            this.labelCelsius.TabIndex = 1;
            this.labelCelsius.Text = "Температура по цельсию";
            // 
            // textBoxCelsius
            // 
            this.textBoxCelsius.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.textBoxCelsius.Location = new System.Drawing.Point(383, 55);
            this.textBoxCelsius.Name = "textBoxCelsius";
            this.textBoxCelsius.Size = new System.Drawing.Size(222, 26);
            this.textBoxCelsius.TabIndex = 2;
            // 
            // btnToFahrenheit
            // 
            this.btnToFahrenheit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToFahrenheit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnToFahrenheit.Location = new System.Drawing.Point(115, 121);
            this.btnToFahrenheit.Name = "btnToFahrenheit";
            this.btnToFahrenheit.Size = new System.Drawing.Size(180, 35);
            this.btnToFahrenheit.TabIndex = 3;
            this.btnToFahrenheit.Text = "В Фаренгейты";
            this.btnToFahrenheit.UseVisualStyleBackColor = true;
            this.btnToFahrenheit.Click += new System.EventHandler(this.btnToFahrenheit_Click);
            // 
            // btnToKelvin
            // 
            this.btnToKelvin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToKelvin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnToKelvin.Location = new System.Drawing.Point(425, 121);
            this.btnToKelvin.Name = "btnToKelvin";
            this.btnToKelvin.Size = new System.Drawing.Size(180, 35);
            this.btnToKelvin.TabIndex = 4;
            this.btnToKelvin.Text = "В Кельвины";
            this.btnToKelvin.UseVisualStyleBackColor = true;
            this.btnToKelvin.Click += new System.EventHandler(this.btnToKelvin_Click);
            // 
            // labelFarenheit
            // 
            this.labelFarenheit.AutoSize = true;
            this.labelFarenheit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.labelFarenheit.Location = new System.Drawing.Point(111, 192);
            this.labelFarenheit.Name = "labelFarenheit";
            this.labelFarenheit.Size = new System.Drawing.Size(98, 20);
            this.labelFarenheit.TabIndex = 5;
            this.labelFarenheit.Text = "Фаренгейт:";
            // 
            // labelKelvin
            // 
            this.labelKelvin.AutoSize = true;
            this.labelKelvin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.labelKelvin.Location = new System.Drawing.Point(111, 250);
            this.labelKelvin.Name = "labelKelvin";
            this.labelKelvin.Size = new System.Drawing.Size(78, 20);
            this.labelKelvin.TabIndex = 6;
            this.labelKelvin.Text = "Кельвин:";
            // 
            // btnClear
            // 
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnClear.Location = new System.Drawing.Point(115, 339);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(105, 33);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnExit.Location = new System.Drawing.Point(244, 339);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(104, 33);
            this.btnExit.TabIndex = 8;
            this.btnExit.Text = "Выход";
            this.btnExit.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(724, 412);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.labelKelvin);
            this.Controls.Add(this.labelFarenheit);
            this.Controls.Add(this.btnToKelvin);
            this.Controls.Add(this.btnToFahrenheit);
            this.Controls.Add(this.textBoxCelsius);
            this.Controls.Add(this.labelCelsius);
            this.Controls.Add(this.labelTitle);
            this.Name = "Form1";
            this.Text = "Задание 3";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelCelsius;
        private System.Windows.Forms.TextBox textBoxCelsius;
        private System.Windows.Forms.Button btnToFahrenheit;
        private System.Windows.Forms.Button btnToKelvin;
        private System.Windows.Forms.Label labelFarenheit;
        private System.Windows.Forms.Label labelKelvin;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExit;
    }
}

