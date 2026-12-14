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

namespace Reading_analog_input
{
    public partial class frmTargil9 : Form
    {
        public frmTargil9()
        {
            InitializeComponent();
            serialPort1.PortName = "COM3";
            serialPort1.BaudRate = 9600;
            serialPort1.DtrEnable = true;
            serialPort1.Open();

            serialPort1.DataReceived += serialPort1_DataReceived;
        }

        Random rnd = new Random();
        int Dice;
        private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string line = serialPort1.ReadLine();
            this.BeginInvoke(new LineReceivedEvent(LineReceived), line);
        }
        private delegate void LineReceivedEvent(string line);
        //מסמל ארוע (ברק) ושני קליקים עם העכבר PROPERTIES פותחים את הארוע מחלון 
        private void LineReceived(string line)
        {
            
            label1.Text = line;
            line = line.Trim();
            if (line!="" && line=="1")
            {
                Dice = rnd.Next(1, 7);
                txtDice.Text = Dice.ToString();
            }
            

            //progressBar1.Value = int.Parse(line);
        }
    }
}
