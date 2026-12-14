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
    public partial class frmTargil3 : Form
    {
        string T,Date="";
        int x,sum=0,A=0,B=0,C=0,D=0,E=0,F=0;
        char G;
        Boolean Pass = true;
        public frmTargil3()
        {
            InitializeComponent();
        }

        private void butTicket_Click(object sender, EventArgs e)
        {
            T = txtTicket.Text;
            G=char.Parse(txtG.Text);
            CheckTicket();
            CeckCode();
            if (!Pass) MessageBox.Show(("כרטיס לא תקין");
            else CountGate();
        }

        private void CheckTicket()
        {
            for (x=0;x<6;x++) Date=Date+T[x].ToString();
            if (T == Date) MessageBox.Show("תאריך נכון");
            else
            {
                MessageBox.Show("תאריך שגוי");
                Pass = false;
            }
            if (G == T[6]) MessageBox.Show("שער נכון");
            else
            {
                MessageBox.Show("שער שגוי");
                Pass = false;
            }
        }

        private void CeckCode()
        {
            for (x = 0; x < 6; x++) sum = sum + int.Parse(T[x].ToString());// A סכום הספרות עד תו
            for (x = 7; x < 11; x++) sum = sum + int.Parse(T[x].ToString()) //ועד ספרת הבקורת A סכום הספרות מתו
            if (sum>9) sum=sum/10 + sum%10;
            if (int.Parse(T[11].ToString())!=sum) Pass=false;
        }

        private void CountGate()
        {
            if (G == 'A') A++;
            if (G == 'B') B++;
            if (G == 'C') C++;
            if (G == 'D') D++;
            if (G == 'E') E++;
            if (G == 'F') F++;
            MessageBox.Show("A+" + A.ToString() + " " + "B=" + B.ToString() +" " + "C=" + C.ToString() + " " + "D=" + D.ToString() + " " + "E+" + E.ToString() + " " + "F+" + F.ToString());
        }
    }
}
