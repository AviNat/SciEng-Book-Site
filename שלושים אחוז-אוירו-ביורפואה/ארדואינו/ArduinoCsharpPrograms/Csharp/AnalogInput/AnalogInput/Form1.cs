using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports; // חובה להוסיף את הספריה שעובדת מול הפורטים של המחשב


namespace AnalogInput
{
    public partial class frmReadAnalogInput : Form
    {
        public frmReadAnalogInput()
        {
            InitializeComponent();
            serialPort1.PortName = "COM3";
            serialPort1.BaudRate = 9600;
            serialPort1.DtrEnable = true;
            serialPort1.DataReceived += serialPort1_DataReceived;
        }

        private void butReadA0_Click(object sender, EventArgs e)
        {
            txtA0.Visible = true;
            butCloseConnection.Enabled = true;
            serialPort1.Open();
        }

        private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string line = serialPort1.ReadLine();
            this.BeginInvoke(new LineReceivedEvent(LineReceived), line);
        }
        private delegate void LineReceivedEvent(string line);
        //מסמל ארוע (ברק) ושני קליקים עם העכבר PROPERTIES פותחים את הארוע מחלון 
        private void LineReceived(string line)
        {
            txtA0.Text = line;

            //progressBar1.Value = int.Parse(line);
        }

        private void frmReadAnalogInput_Load(object sender, EventArgs e)
        {
            txtA0.Visible = false;
        }

        private void butCloseConnection_Click(object sender, EventArgs e)
        {
            serialPort1.Close();
            butCloseConnection.Enabled = false;
        }
    }
}
