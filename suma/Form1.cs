using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace suma
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSumar_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"La suma es: {Convert.ToInt32(texbNum1.Text) + Convert.ToInt32(texbNumero2.Text)}");
        }

        private void texbNum1_TextChanged(object sender, EventArgs e)
        {

        }

        private void texbNumero2_TextChanged(object sender, EventArgs e)
        {

        }

        private void tnLimpiar_Click(object sender, EventArgs e)
        {
            texbNum1.Clear();
            texbNumero2.Clear();
        }
    }
}
