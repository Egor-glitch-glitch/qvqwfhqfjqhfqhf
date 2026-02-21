namespace PasswordApp
{
    partial class generator1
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
            this.txtGeneratedPassword = new System.Windows.Forms.TextBox();
            this.txtPasswordToCheck = new System.Windows.Forms.TextBox();
            this.cmbComplexity = new System.Windows.Forms.ComboBox();
            this.nudLength = new System.Windows.Forms.NumericUpDown();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.lblStrength = new System.Windows.Forms.Label();
            this.progressStrength = new System.Windows.Forms.ProgressBar();
            this.lblComplexity = new System.Windows.Forms.Label();
            this.btnCopy = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudLength)).BeginInit();
            this.SuspendLayout();
            // 
            // txtGeneratedPassword
            // 
            this.txtGeneratedPassword.Location = new System.Drawing.Point(299, 113);
            this.txtGeneratedPassword.Name = "txtGeneratedPassword";
            this.txtGeneratedPassword.ReadOnly = true;
            this.txtGeneratedPassword.Size = new System.Drawing.Size(240, 22);
            this.txtGeneratedPassword.TabIndex = 0;
            // 
            // txtPasswordToCheck
            // 
            this.txtPasswordToCheck.Location = new System.Drawing.Point(296, 326);
            this.txtPasswordToCheck.Name = "txtPasswordToCheck";
            this.txtPasswordToCheck.Size = new System.Drawing.Size(243, 22);
            this.txtPasswordToCheck.TabIndex = 1;
            this.txtPasswordToCheck.TextChanged += new System.EventHandler(this.txtPasswordToCheck_TextChanged);
            // 
            // cmbComplexity
            // 
            this.cmbComplexity.FormattingEnabled = true;
            this.cmbComplexity.Items.AddRange(new object[] {
            "Простой",
            "Средний",
            "Сложный"});
            this.cmbComplexity.Location = new System.Drawing.Point(299, 169);
            this.cmbComplexity.Name = "cmbComplexity";
            this.cmbComplexity.Size = new System.Drawing.Size(121, 24);
            this.cmbComplexity.TabIndex = 2;
            // 
            // nudLength
            // 
            this.nudLength.Location = new System.Drawing.Point(94, 171);
            this.nudLength.Name = "nudLength";
            this.nudLength.Size = new System.Drawing.Size(120, 22);
            this.nudLength.TabIndex = 3;
            // 
            // btnGenerate
            // 
            this.btnGenerate.Location = new System.Drawing.Point(553, 169);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(192, 23);
            this.btnGenerate.TabIndex = 4;
            this.btnGenerate.Text = "Кнопка генерации";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // lblStrength
            // 
            this.lblStrength.AutoSize = true;
            this.lblStrength.Location = new System.Drawing.Point(345, 291);
            this.lblStrength.Name = "lblStrength";
            this.lblStrength.Size = new System.Drawing.Size(121, 16);
            this.lblStrength.TabIndex = 5;
            this.lblStrength.Text = "Метка сложности";
            this.lblStrength.Click += new System.EventHandler(this.lblStrength_Click);
            // 
            // progressStrength
            // 
            this.progressStrength.Location = new System.Drawing.Point(94, 22);
            this.progressStrength.Name = "progressStrength";
            this.progressStrength.Size = new System.Drawing.Size(651, 33);
            this.progressStrength.TabIndex = 6;
            // 
            // lblComplexity
            // 
            this.lblComplexity.AutoSize = true;
            this.lblComplexity.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblComplexity.Location = new System.Drawing.Point(296, 3);
            this.lblComplexity.Name = "lblComplexity";
            this.lblComplexity.Size = new System.Drawing.Size(152, 16);
            this.lblComplexity.TabIndex = 10;
            this.lblComplexity.Text = "Индикатор сложности";
            this.lblComplexity.Click += new System.EventHandler(this.lblComplexity_Click);
            // 
            // btnCopy
            // 
            this.btnCopy.Location = new System.Drawing.Point(594, 113);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(162, 23);
            this.btnCopy.TabIndex = 11;
            this.btnCopy.Text = "Кнопка копирования";
            this.btnCopy.UseVisualStyleBackColor = true;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(296, 94);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(243, 16);
            this.label1.TabIndex = 12;
            this.label1.Text = "Поле для сгенерированного пароля";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(327, 307);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(183, 16);
            this.label2.TabIndex = 13;
            this.label2.Text = "Поле для проверки пароля";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(299, 147);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(125, 16);
            this.label3.TabIndex = 14;
            this.label3.Text = "список сложности";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(94, 146);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(137, 16);
            this.label4.TabIndex = 15;
            this.label4.Text = "Поле выбора длины";
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(330, 354);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(151, 23);
            this.btnClear.TabIndex = 16;
            this.btnClear.Text = "Кнопка очистки";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // generator1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCopy);
            this.Controls.Add(this.lblComplexity);
            this.Controls.Add(this.progressStrength);
            this.Controls.Add(this.lblStrength);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.nudLength);
            this.Controls.Add(this.cmbComplexity);
            this.Controls.Add(this.txtPasswordToCheck);
            this.Controls.Add(this.txtGeneratedPassword);
            this.Name = "generator1";
            this.Text = "generator_parolei";
            ((System.ComponentModel.ISupportInitialize)(this.nudLength)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtGeneratedPassword;
        private System.Windows.Forms.TextBox txtPasswordToCheck;
        private System.Windows.Forms.ComboBox cmbComplexity;
        private System.Windows.Forms.NumericUpDown nudLength;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Label lblStrength;
        private System.Windows.Forms.ProgressBar progressStrength;
        private System.Windows.Forms.Label lblComplexity;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnClear;
    }
}

