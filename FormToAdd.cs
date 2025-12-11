using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using lab2.ModelEF;

namespace lab2
{
    public partial class FormToAdd : Form
    {
        public FormToAdd()
        {
            InitializeComponent();
        }
        private string Pic_Name;
        private List<Motorbike> vsMotorbike = FormShowMot.DB.Motorbike.ToList();
        private void FormToAdd_Load(object sender, EventArgs e)
        {

        }
        private void buttonBackSpace_Click(object sender, EventArgs e)
        {
            FormShowMot form = new FormShowMot();
            form.Visible = true;
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Файлы изображений (*.bmp, *.jpg *.png)|*.bmp; *.jpg; *.png";
            DialogResult result = ofd.ShowDialog();
            if (result == DialogResult.OK)
            { 
                Pic_Name = ofd.FileName;
                pictureBox1.Image = Image.FromFile(ofd.FileName);
            }
            
        }
        private int Flpus1()
        {
            int max = 0;
            foreach (Motorbike TB in vsMotorbike)
                if (max < TB.ID) max = TB.ID;
            return ++max;
        }

        private void KeyPress_Model(object sender, KeyPressEventArgs e)
        {
        }

        private void KeyPress_Brand(object sender, KeyPressEventArgs e)
        {
        }

        private void KeyPress_Price(object sender, KeyPressEventArgs e)
        {

        }

        private void KeyPress_Horsepower(object sender, KeyPressEventArgs e)
        {

        }

        private void KeyPress_Mileage(object sender, KeyPressEventArgs e)
        {

        }

        private void buttonAddMotorbike_Click(object sender, EventArgs e)
        {
            if (textBoxBrand.Text == "" || textBoxModel.Text == "")
            {
                MessageBox.Show("Все полня должны быть заполнены");
                return;
            }
            if (!File.Exists(Pic_Name))
            {
                MessageBox.Show("Файл не найден");
                return;
            }
            Motorbike Nmotorbike = new Motorbike();
            Nmotorbike.ID = Flpus1();
            Nmotorbike.Brand = textBoxBrand.Text;
            Nmotorbike.Model = textBoxModel.Text;
            Nmotorbike.Price = Convert.ToSingle(textBoxPrice.Text);
            Nmotorbike.Horsepower = Convert.ToInt32(textBoxHorsepower.Text);
            Nmotorbike.Mileage = Convert.ToInt32(textBoxMileage.Text);
            Nmotorbike.Picture = $@"{Flpus1()}{Path.GetExtension(Pic_Name)}";
            //File.Copy(Pic_Name, $@"{Flpus1()}{Path.GetExtension(Pic_Name)}");
            string imagesFolder = Path.Combine("C:\\Users\\Admin\\Desktop\\Шарага\\РКИС\\РКИС_ЛР2", "bin", "Debug", "Pictures");
            //string newFileName = $"{Guid.NewGuid()}{Path.GetExtension(Pic_Name)}";
            //string destinationPath = Path.Combine(imagesFolder, Pic_Name);
            string destinationFilePath = Path.Combine(imagesFolder, $@"{Flpus1()}{Path.GetExtension(Pic_Name)}");
            File.Copy(Pic_Name, destinationFilePath);
            try
            {
                FormShowMot.DB.Motorbike.Add(Nmotorbike);
                FormShowMot.DB.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            MessageBox.Show("Данные успешно добавлены");
            FormShowMot form = new FormShowMot();
            form.Visible = true;
            this.Close();
        }
    }
}
