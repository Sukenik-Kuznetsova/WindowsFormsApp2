namespace WindowsFormsApp2
{
    partial class Form3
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label horsepowerLabel;
            System.Windows.Forms.Label milLabel;
            System.Windows.Forms.Label modelLabel;
            System.Windows.Forms.Label priceLabel;
            System.Windows.Forms.Label brandLabel;
            this.horsepowerTextBox = new System.Windows.Forms.TextBox();
            this.milTextBox = new System.Windows.Forms.TextBox();
            this.modelTextBox = new System.Windows.Forms.TextBox();
            this.priceTextBox = new System.Windows.Forms.TextBox();
            this.table_MotorbikeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.brandComboBox = new System.Windows.Forms.ComboBox();
            horsepowerLabel = new System.Windows.Forms.Label();
            milLabel = new System.Windows.Forms.Label();
            modelLabel = new System.Windows.Forms.Label();
            priceLabel = new System.Windows.Forms.Label();
            brandLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.table_MotorbikeBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // horsepowerLabel
            // 
            horsepowerLabel.AutoSize = true;
            horsepowerLabel.Location = new System.Drawing.Point(23, 210);
            horsepowerLabel.Name = "horsepowerLabel";
            horsepowerLabel.Size = new System.Drawing.Size(67, 13);
            horsepowerLabel.TabIndex = 3;
            horsepowerLabel.Text = "Horsepower:";
            // 
            // horsepowerTextBox
            // 
            this.horsepowerTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table_MotorbikeBindingSource, "Horsepower", true));
            this.horsepowerTextBox.Location = new System.Drawing.Point(105, 207);
            this.horsepowerTextBox.Name = "horsepowerTextBox";
            this.horsepowerTextBox.Size = new System.Drawing.Size(163, 20);
            this.horsepowerTextBox.TabIndex = 4;
            this.horsepowerTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.KeyPressMil);
            // 
            // milLabel
            // 
            milLabel.AutoSize = true;
            milLabel.Location = new System.Drawing.Point(23, 245);
            milLabel.Name = "milLabel";
            milLabel.Size = new System.Drawing.Size(22, 13);
            milLabel.TabIndex = 5;
            milLabel.Text = "mil:";
            // 
            // milTextBox
            // 
            this.milTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table_MotorbikeBindingSource, "mil", true));
            this.milTextBox.Location = new System.Drawing.Point(105, 242);
            this.milTextBox.Name = "milTextBox";
            this.milTextBox.Size = new System.Drawing.Size(163, 20);
            this.milTextBox.TabIndex = 6;
            this.milTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.KeyPressMil);
            // 
            // modelLabel
            // 
            modelLabel.AutoSize = true;
            modelLabel.Location = new System.Drawing.Point(22, 134);
            modelLabel.Name = "modelLabel";
            modelLabel.Size = new System.Drawing.Size(39, 13);
            modelLabel.TabIndex = 7;
            modelLabel.Text = "Model:";
            // 
            // modelTextBox
            // 
            this.modelTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table_MotorbikeBindingSource, "Model", true));
            this.modelTextBox.Location = new System.Drawing.Point(105, 127);
            this.modelTextBox.Name = "modelTextBox";
            this.modelTextBox.Size = new System.Drawing.Size(163, 20);
            this.modelTextBox.TabIndex = 8;
            // 
            // priceLabel
            // 
            priceLabel.AutoSize = true;
            priceLabel.Location = new System.Drawing.Point(23, 171);
            priceLabel.Name = "priceLabel";
            priceLabel.Size = new System.Drawing.Size(34, 13);
            priceLabel.TabIndex = 11;
            priceLabel.Text = "Price:";
            // 
            // priceTextBox
            // 
            this.priceTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table_MotorbikeBindingSource, "Price", true));
            this.priceTextBox.Location = new System.Drawing.Point(105, 171);
            this.priceTextBox.Name = "priceTextBox";
            this.priceTextBox.Size = new System.Drawing.Size(163, 20);
            this.priceTextBox.TabIndex = 12;
            this.priceTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.KeyPressPrice);
            // 
            // table_MotorbikeBindingSource
            // 
            this.table_MotorbikeBindingSource.DataSource = typeof(WindowsFormsApp2.ModelEF.Table_Motorbike);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pictureBox1.Location = new System.Drawing.Point(305, 66);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(303, 157);
            this.pictureBox1.TabIndex = 13;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.ClickPictureBox);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(13, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(89, 34);
            this.button1.TabIndex = 14;
            this.button1.Text = "Назад";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.ClickBack);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(393, 309);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(149, 39);
            this.button2.TabIndex = 14;
            this.button2.Text = "Добавить";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.ClickAdd2);
            // 
            // brandLabel
            // 
            brandLabel.AutoSize = true;
            brandLabel.Location = new System.Drawing.Point(23, 84);
            brandLabel.Name = "brandLabel";
            brandLabel.Size = new System.Drawing.Size(38, 13);
            brandLabel.TabIndex = 14;
            brandLabel.Text = "Brand:";
            // 
            // brandComboBox
            // 
            this.brandComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table_MotorbikeBindingSource, "Brand", true));
            this.brandComboBox.FormattingEnabled = true;
            this.brandComboBox.Location = new System.Drawing.Point(105, 84);
            this.brandComboBox.Name = "brandComboBox";
            this.brandComboBox.Size = new System.Drawing.Size(163, 21);
            this.brandComboBox.TabIndex = 15;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(639, 423);
            this.Controls.Add(brandLabel);
            this.Controls.Add(this.brandComboBox);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(horsepowerLabel);
            this.Controls.Add(this.horsepowerTextBox);
            this.Controls.Add(milLabel);
            this.Controls.Add(this.milTextBox);
            this.Controls.Add(modelLabel);
            this.Controls.Add(this.modelTextBox);
            this.Controls.Add(priceLabel);
            this.Controls.Add(this.priceTextBox);
            this.Name = "Form3";
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.LoadForm2);
            ((System.ComponentModel.ISupportInitialize)(this.table_MotorbikeBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.BindingSource table_MotorbikeBindingSource;
        private System.Windows.Forms.TextBox horsepowerTextBox;
        private System.Windows.Forms.TextBox milTextBox;
        private System.Windows.Forms.TextBox modelTextBox;
        private System.Windows.Forms.TextBox priceTextBox;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ComboBox brandComboBox;
    }
}