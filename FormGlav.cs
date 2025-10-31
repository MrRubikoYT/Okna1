using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Okna1
{
    public partial class FormGlav : Form
    {
        public FormGlav()
        {
            InitializeComponent();
        }

        private void клиентыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormClient myFormclient = new FormClient();
            myFormclient.Show();

        }

        private void составЗаказаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormZakaz myFormzakaz = new FormZakaz();
            myFormzakaz.Show();
        }

        private void составыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSostav myFormsostav = new FormSostav();
            myFormsostav.Show();
        }

        private void материалыToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormMaterial myFormmaterial = new FormMaterial();
            myFormmaterial.Show();
        }

        private void ручкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormRuchka myFormruchka = new FormRuchka();
            myFormruchka.Show();
        }

        private void петлиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPetli myFormpetli = new FormPetli();
            myFormpetli.Show();
        }

        private void замкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormZamok myFormzamok = new FormZamok();
            myFormzamok.Show();
        }

        private void FormGlav_Load(object sender, EventArgs e)
        {

        }

        private void отчетыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormOtchet myFormotchet = new FormOtchet();
            myFormotchet.Show();
        }
    }
}
