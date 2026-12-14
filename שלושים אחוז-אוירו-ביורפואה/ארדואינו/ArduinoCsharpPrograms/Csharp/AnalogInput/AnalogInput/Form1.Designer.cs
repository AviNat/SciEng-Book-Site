namespace AnalogInput
{
    partial class frmReadAnalogInput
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
            this.butReadA0 = new System.Windows.Forms.Button();
            this.txtA0 = new System.Windows.Forms.TextBox();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.butCloseConnection = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // butReadA0
            // 
            this.butReadA0.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butReadA0.Location = new System.Drawing.Point(237, 302);
            this.butReadA0.Name = "butReadA0";
            this.butReadA0.Size = new System.Drawing.Size(205, 82);
            this.butReadA0.TabIndex = 0;
            this.butReadA0.Text = "קריאה מארדואינו";
            this.butReadA0.UseVisualStyleBackColor = true;
            this.butReadA0.Click += new System.EventHandler(this.butReadA0_Click);
            // 
            // txtA0
            // 
            this.txtA0.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtA0.Location = new System.Drawing.Point(308, 146);
            this.txtA0.Name = "txtA0";
            this.txtA0.Size = new System.Drawing.Size(187, 30);
            this.txtA0.TabIndex = 1;
            this.txtA0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // serialPort1
            // 
            this.serialPort1.PortName = "COM3";
            this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
            // 
            // butCloseConnection
            // 
            this.butCloseConnection.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butCloseConnection.Location = new System.Drawing.Point(490, 302);
            this.butCloseConnection.Name = "butCloseConnection";
            this.butCloseConnection.Size = new System.Drawing.Size(205, 82);
            this.butCloseConnection.TabIndex = 2;
            this.butCloseConnection.Text = "סגירת ערוץ התקשורת";
            this.butCloseConnection.UseVisualStyleBackColor = true;
            this.butCloseConnection.Click += new System.EventHandler(this.butCloseConnection_Click);
            // 
            // frmReadAnalogInput
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.butCloseConnection);
            this.Controls.Add(this.txtA0);
            this.Controls.Add(this.butReadA0);
            this.Name = "frmReadAnalogInput";
            this.Text = "קריאה מכניסה אנלוגית";
            this.Load += new System.EventHandler(this.frmReadAnalogInput_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button butReadA0;
        private System.Windows.Forms.TextBox txtA0;
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.Button butCloseConnection;
    }
}

