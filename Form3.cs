using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp2.ModelEF;

namespace WindowsFormsApp2
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        private string Pic_Name;
        private List<Table_Motorbike> vstable_Motorbikes = Form1.DB.Table_Motorbike.ToList();
        private void LoadForm2(object sender, EventArgs e)
        {
            List<string> dictBarnd = new List<string>();
            foreach (Table_Motorbike TB in vstable_Motorbikes)
                dictBarnd.Add(TB.Brand);
            dictBarnd = dictBarnd.Distinct().ToList();
            brandComboBox.DataSource = dictBarnd;


        }

        private void ClickBack(object sender, EventArgs e)
        {
            Form1 fm = new Form1();
            fm.Visible = true;
            this.Close();
        }

        private void ClickAdd2(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(brandComboBox.Text) || String.IsNullOrEmpty(modelTextBox.Text))
            {
                MessageBox.Show("Заполните все поля Модель и Марка!");
                return;
            }
            try
            {
                Convert.ToInt32(milTextBox.Text);
                Convert.ToInt32(horsepowerTextBox.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В полях Л/С и Пробег, могут быть только целоцичленные данные");
                return;
            }
            try
            {
                Convert.ToSingle(priceTextBox.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В поле Цена, могут быть только чсла с плавующей точкой");
            }
            if (!File.Exists(Pic_Name))
            {
                MessageBox.Show("Невозможно найти файл!");
            }
            File.Copy(Pic_Name, $@"Pictures\{FLplus1()}{Path.GetExtension(Pic_Name)}");
            Table_Motorbike NMotorbike = new Table_Motorbike();
            NMotorbike.ID = FLplus1();
            NMotorbike.Brand = brandComboBox.Text;
            NMotorbike.Model = modelTextBox.Text;
            NMotorbike.Price = Convert.ToSingle(priceTextBox.Text);
            NMotorbike.Horsepower = Convert.ToInt32(horsepowerTextBox.Text);
            NMotorbike.mil = Convert.ToInt32(milTextBox.Text);
            NMotorbike.Picture = $@"{FLplus1()}{Path.GetExtension(Pic_Name)}";
            try
            {
                Form1.DB.Table_Motorbike.Add(NMotorbike);
                Form1.DB.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            MessageBox.Show("Данные успешно добавленны!");
            Form1 form = new Form1();
            form.Visible = true;
            this.Close();

            foreach (TextBox texy in this.Controls.OfType<TextBox>())
                texy.Text = null;
            brandComboBox.SelectedIndex = 0;
            pictureBox1.Image = null;
            Pic_Name = null;
        }

        private void ClickPictureBox(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Файлы изображений (*.bmp,*.jpg, *.png)|*.bmp,*.jpg, *.png";
            DialogResult result = openFileDialog.ShowDialog();
            if (DialogResult.OK == result)
            {
                Pic_Name = openFileDialog.FileName;
                pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
            }

        }

        private void KeyPressPrice(object sender, KeyPressEventArgs e)
        {

        }

        private void KeyPressLC(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 46)
                e.Handled = true;
        }

        private void KeyPressMil(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 46)
                e.Handled = true;
        }
        private int FLplus1()
        {
            int max = 0;
            foreach (Table_Motorbike TB in vstable_Motorbikes)
                if (max < TB.ID) max = TB.ID;
            return ++max;
        }
    }
}
