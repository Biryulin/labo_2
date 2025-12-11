using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using РКИС_ЛР2.ModelEF;
using System.IO;

namespace lab2
{
    public partial class FormShowMot : Form
    {
        public FormShowMot()
        {
            InitializeComponent();
        }
        public static ModelDB DB = new ModelDB();

        private void FormShowMot_Load(object sender, EventArgs e)
        {
            motorbikeBindingSource.DataSource = DB.Motorbike.ToList();
            if (DB.Motorbike.ToList().Count == 0) return;
            int ID = (int)dataGridView1.CurrentRow.Cells[0].Value;
            pictureBox1.Image = Image.FromFile($@"Pictures\{DB.Motorbike.Find(ID).Picture}");
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            FormToAdd form = new FormToAdd();
            this.Visible = false;
            form.Show();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (DB.Motorbike.ToList().Count == 0)
            {
                MessageBox.Show("Данные отсутствуеют");
                return;
            }
            Motorbike CurretMoto = DB.Motorbike.Find((int)dataGridView1.CurrentRow.Cells[0].Value);
            DialogResult result = MessageBox.Show($"ВЫ действительно хотите удалить объект с ID - {CurretMoto.ID}?", "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    DB.Motorbike.Remove(CurretMoto);
                    DB.SaveChanges();
                    File.Delete($@"Pictures\{CurretMoto.Picture}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    motorbikeBindingSource.DataSource = DB.Motorbike.ToList();
                    pictureBox1.Image = null;
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (DB.Motorbike.ToList().Count == 0) return;
            int ID = (int)dataGridView1.CurrentRow.Cells[0].Value;
            pictureBox1.Image = Image.FromFile($@"Pictures\{DB.Motorbike.Find(ID).Picture}");
        }
    }
}
