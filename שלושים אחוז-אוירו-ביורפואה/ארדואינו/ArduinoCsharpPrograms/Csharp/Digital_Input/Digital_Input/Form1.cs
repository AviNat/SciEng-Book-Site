using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Digital_Input
{
    public partial class frmDigitalInput : Form
    {
        public frmDigitalInput()
        {
            InitializeComponent();
            serialPort1.PortName = "COM3";
            serialPort1.BaudRate = 9600;
            serialPort1.Open();
            serialPort1.DataReceived += serialPort1_DataReceived;
        }
        int bit;
        private void serialPort1_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            string line = serialPort1.ReadLine();
            this.BeginInvoke(new LineReceivedEvent(LineReceived), line);
        }
        private delegate void LineReceivedEvent(string line);

        //מסמל ארוע (ברק) ושני קליקים עם העכבר PROPERTIES פותחים את הארוע מחלון 
        private void LineReceived(string line)
        {
            //What to do with the received line here
            txtDigital_Input.Text =line;
            line = line.Trim();
            if (line != null && (line=="0"||line=="1"))
            {
                bit = int.Parse(line);
                if (bit == 0) butLed.BackColor = Color.Red;
                else butLed.BackColor = Color.Green;
            }
        }

    }
}
