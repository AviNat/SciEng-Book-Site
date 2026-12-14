using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Targil_8
{
    public partial class frmBlinking : Form
    {
        public frmBlinking()
        {
            InitializeComponent();
        }

        double DelayTime; String Value;

        private void butBlinking_Click(object sender, EventArgs e)
        {
            DelayTime = double.Parse(txtBlinkingTime.Text)*1000;
            //txtBlinkingTime.Text = DelayTime.ToString();
            Value = "1";
            timer1.Interval = (int)DelayTime;
            timer1.Enabled = true;
        }

        private void butStopBlinking_Click(object sender, EventArgs e)
        {
            Value = "0";
            serialPort1.Write(Value);
            timer1.Enabled = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Value == "1") // רואה את הספרה 1 בבסיס 16
              Value = "0";
            else
                Value = "1";
           serialPort1.Write(Value);
        }

        private void frmBlinking_Load(object sender, EventArgs e)
        {
            txtBlinkingTime.Text = "1";
            serialPort1.PortName = "COM3";
            serialPort1.BaudRate = 9600;
            serialPort1.DtrEnable = true;
            serialPort1.Open();
        }
    }
}
