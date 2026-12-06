using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HayvanSesCikarma
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            

        }

        private void btnSesCikar_Click(object sender, EventArgs e)
        {
            if (cmbHayvan.SelectedItem == null)
            {
                MessageBox.Show("Lütfen Bir Hayvan Seçiniz");
                return;
            }
            string secilen = cmbHayvan.SelectedItem.ToString();
           
            Hayvan hayvan;

            if (secilen == "Kopek")
            {
                hayvan = new Kopek("Kopek");
            }
            else if (secilen == "Kedi")
            {
                hayvan = new Kedi("Kedi");
            }
            else if (secilen == "Ordek")
            {
                hayvan = new Ordek("Ordek");
            }
            else if (secilen == "Inek")
            {
                hayvan = new Inek("Inek");
            }

            else
            {
                MessageBox.Show("Lütfen Bir Hayvan Seçiniz");
                return;  //eger bu olmazsa asagıdaki txtSes.Text=hayvan.SesCikar(); kısmında hayvan nesnesi tanımlanmadığı için hata verir.

            }
            txtSes.Text = hayvan.SesCikar();

        }
    }
}
