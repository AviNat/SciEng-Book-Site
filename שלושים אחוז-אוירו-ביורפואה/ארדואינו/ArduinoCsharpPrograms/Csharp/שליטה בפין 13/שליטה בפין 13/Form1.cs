using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace שליטה_בפין_13
{
    public partial class frmControlPin13 : Form
    {
        public frmControlPin13()
        {
            InitializeComponent();
            serialPort1.PortName = "COM3";
            serialPort1.BaudRate = 9600;
            serialPort1.Open();
            butLed13OnOff.BackColor = Color.Red;
            serialPort1.Write ("0");
        }

        private void butLed13OnOff_Click(object sender, EventArgs e)
        {
            if (butLed13OnOff.BackColor == Color.Red)
            {
                serialPort1.Write("1");
                butLed13OnOff.BackColor = Color.Green;
            }
            else
            {
                serialPort1.Write("0");
                butLed13OnOff.BackColor = Color.Red;
            }
        }
    }
}
