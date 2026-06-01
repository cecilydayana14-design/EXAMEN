using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXAMEN
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte Nota1 = byte.Parse(textNota1.Text);
            byte Nota2 = byte.Parse(textNota2.Text);
            byte Nota3 = byte.Parse(textNota3.Text);
            byte Nota4 = byte.Parse(textNota4.Text);
            float Promedio =((Nota1+Nota2+Nota3+Nota4)/4);
            MessageBox.Show("El Promedio es =" + Promedio);
        }
    }
}
