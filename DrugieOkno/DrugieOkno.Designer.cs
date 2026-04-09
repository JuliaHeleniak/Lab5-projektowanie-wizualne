namespace Lab3
{
    partial class OknoDodawania
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBoxImie = new TextBox();
            textBoxNazwisko = new TextBox();
            textBoxWiek = new TextBox();
            button1 = new Button();
            button2 = new Button();
            comboBoxStanowisko = new ComboBox();
            SuspendLayout();
            // 
            // textBoxImie
            // 
            textBoxImie.Location = new Point(69, 73);
            textBoxImie.Name = "textBoxImie";
            textBoxImie.Size = new Size(151, 27);
            textBoxImie.TabIndex = 0;
            // 
            // textBoxNazwisko
            // 
            textBoxNazwisko.Location = new Point(69, 145);
            textBoxNazwisko.Name = "textBoxNazwisko";
            textBoxNazwisko.Size = new Size(151, 27);
            textBoxNazwisko.TabIndex = 1;
            // 
            // textBoxWiek
            // 
            textBoxWiek.Location = new Point(69, 217);
            textBoxWiek.Name = "textBoxWiek";
            textBoxWiek.Size = new Size(151, 27);
            textBoxWiek.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(102, 371);
            button1.Name = "button1";
            button1.Size = new Size(118, 33);
            button1.TabIndex = 4;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(269, 371);
            button2.Name = "button2";
            button2.Size = new Size(110, 33);
            button2.TabIndex = 5;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // comboBoxStanowisko
            // 
            comboBoxStanowisko.FormattingEnabled = true;
            comboBoxStanowisko.Location = new Point(69, 290);
            comboBoxStanowisko.Name = "comboBoxStanowisko";
            comboBoxStanowisko.Size = new Size(151, 28);
            comboBoxStanowisko.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(512, 450);
            Controls.Add(comboBoxStanowisko);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBoxWiek);
            Controls.Add(textBoxNazwisko);
            Controls.Add(textBoxImie);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxImie;
        private TextBox textBoxNazwisko;
        private TextBox textBoxWiek;
        private Button button1;
        private Button button2;
        private ComboBox comboBoxStanowisko;
    }
}
