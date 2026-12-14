namespace ProgressBar
{
    partial class frmProgressBar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.butBarA1 = new System.Windows.Forms.Button();
            this.butBarA0 = new System.Windows.Forms.Button();
            this.lblA1 = new System.Windows.Forms.Label();
            this.lblA0 = new System.Windows.Forms.Label();
            this.txtA0 = new System.Windows.Forms.TextBox();
            this.txtA1 = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.butStart = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(185, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(374, 25);
            this.label1.TabIndex = 5;
            this.label1.Text = "מד התנגדות בהתאם לשינוי הפוטנציומטרים";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel1.Controls.Add(this.butBarA1);
            this.panel1.Controls.Add(this.butBarA0);
            this.panel1.Controls.Add(this.lblA1);
            this.panel1.Controls.Add(this.lblA0);
            this.panel1.Location = new System.Drawing.Point(150, 81);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(443, 92);
            this.panel1.TabIndex = 6;
            // 
            // butBarA1
            // 
            this.butBarA1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.butBarA1.Location = new System.Drawing.Point(75, 53);
            this.butBarA1.Name = "butBarA1";
            this.butBarA1.Size = new System.Drawing.Size(27, 30);
            this.butBarA1.TabIndex = 8;
            this.butBarA1.UseVisualStyleBackColor = false;
            // 
            // butBarA0
            // 
            this.butBarA0.BackColor = System.Drawing.Color.Red;
            this.butBarA0.Location = new System.Drawing.Point(75, 10);
            this.butBarA0.Name = "butBarA0";
            this.butBarA0.Size = new System.Drawing.Size(27, 31);
            this.butBarA0.TabIndex = 7;
            this.butBarA0.UseVisualStyleBackColor = false;
            // 
            // lblA1
            // 
            this.lblA1.AutoSize = true;
            this.lblA1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblA1.Location = new System.Drawing.Point(14, 53);
            this.lblA1.Name = "lblA1";
            this.lblA1.Size = new System.Drawing.Size(37, 25);
            this.lblA1.TabIndex = 6;
            this.lblA1.Text = "A1";
            // 
            // lblA0
            // 
            this.lblA0.AutoSize = true;
            this.lblA0.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblA0.Location = new System.Drawing.Point(14, 10);
            this.lblA0.Name = "lblA0";
            this.lblA0.Size = new System.Drawing.Size(37, 25);
            this.lblA0.TabIndex = 5;
            this.lblA0.Text = "A0";
            // 
            // txtA0
            // 
            this.txtA0.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtA0.Location = new System.Drawing.Point(34, 92);
            this.txtA0.Name = "txtA0";
            this.txtA0.Size = new System.Drawing.Size(100, 30);
            this.txtA0.TabIndex = 7;
            // 
            // txtA1
            // 
            this.txtA1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtA1.Location = new System.Drawing.Point(34, 133);
            this.txtA1.Name = "txtA1";
            this.txtA1.Size = new System.Drawing.Size(100, 30);
            this.txtA1.TabIndex = 8;
            // 
            // serialPort1
            // 
            this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
            // 
            // butStart
            // 
            this.butStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butStart.Location = new System.Drawing.Point(251, 200);
            this.butStart.Name = "butStart";
            this.butStart.Size = new System.Drawing.Size(175, 39);
            this.butStart.TabIndex = 9;
            this.butStart.Text = "הפעל";
            this.butStart.UseVisualStyleBackColor = true;
            this.butStart.Click += new System.EventHandler(this.butStart_Click);
            // 
            // frmProgressBar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.ClientSize = new System.Drawing.Size(666, 251);
            this.Controls.Add(this.butStart);
            this.Controls.Add(this.txtA1);
            this.Controls.Add(this.txtA0);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Name = "frmProgressBar";
            this.Text = "מד התנגדות";
            this.Load += new System.EventHandler(this.frmProgressBar_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button butBarA1;
        private System.Windows.Forms.Button butBarA0;
        private System.Windows.Forms.Label lblA1;
        private System.Windows.Forms.Label lblA0;
        private System.Windows.Forms.TextBox txtA0;
        private System.Windows.Forms.TextBox txtA1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.Button butStart;
    }
}

