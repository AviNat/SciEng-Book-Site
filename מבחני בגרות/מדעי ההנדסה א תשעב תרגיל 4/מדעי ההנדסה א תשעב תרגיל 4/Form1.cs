using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class frmMolecule : Form
    {
        string Molecule;
        int x;
        public frmMolecule()
        {
            InitializeComponent();
        }

        private void butMolecule_Click(object sender, EventArgs e)
        {
            Molecule = txtMolecule.Text;
            if (Molecule != "0") FindEvents();
        }

        private void FindEvents()
        {
            char ch1 = 'A', ch2 = 'C';
            for (x=1;x<994;x++)
                if (Molecule[x] == ch1 && Molecule[x+1]==ch1 && Molecule[x+2]==ch1 && Molecule[x+3]==ch2 && Molecule[x+4]==ch2) 
                {
                    MessageBox.Show(x.ToString() + " " + Molecule[x - 1] + " " + Molecule[x + 5]);
                    x += 5;
                }
        }
    }
}
