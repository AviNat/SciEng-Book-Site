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

namespace ProgressBar
{
    public partial class frmProgressBar : Form
    {
        public frmProgressBar()
        {
            InitializeComponent();
            serialPort1.PortName = "COM3";
            serialPort1.BaudRate = 9600;
            Bar0 = butBarA0.Width;
            Bar1 = butBarA1.Width;
        }

        int num,digit,Bar0,Bar1, myInt;
        bool isNum;
        private void frmProgressBar_Load(object sender, EventArgs e)
        {
            butBarA0.Width = 0;
            butBarA1.Width = 0;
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
            line = line.Trim();//הורדת מרווחים משני הצדדים של המחרוזת
            if (line != null && int.TryParse(line, out myInt)) // אם ריק וגם מחרוזת מספרית
            {
                num = int.Parse(line);
                digit = num % 10; // LSB שליפת הספרה 
                num = num / 10;

                if (digit == 0) // "אם הנגד המשתנה הכניסה האנלוגית "אפס
                {
                    txtA0.Text = (num/4).ToString();
                    butBarA0.Width = Bar0 + num / 4;//1023/4= 255 הערך המכסימלי יהיה
                }
                else
                {
                    txtA1.Text = (num/4).ToString(); //"אם הנגד המשתנה מכניסה אנלוגית "אחת
                    butBarA1.Width = Bar1 + num / 4;
                }
            }
            
        }        
        private void butStart_Click(object sender, EventArgs e)
        {
            serialPort1.Open();
            butStart.Enabled = false;
        }
    }
}
