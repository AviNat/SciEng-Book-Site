namespace Digital_Input
{
    partial class frmDigitalInput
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
            this.butLed = new System.Windows.Forms.Button();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.txtDigital_Input = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // butLed
            // 
            this.butLed.Location = new System.Drawing.Point(239, 129);
            this.butLed.Name = "butLed";
            this.butLed.Size = new System.Drawing.Size(37, 41);
            this.butLed.TabIndex = 0;
            this.butLed.UseVisualStyleBackColor = true;
            // 
            // serialPort1
            // 
            this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
            // 
            // txtDigital_Input
            // 
            this.txtDigital_Input.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDigital_Input.Location = new System.Drawing.Point(227, 64);
            this.txtDigital_Input.Name = "txtDigital_Input";
            this.txtDigital_Input.Size = new System.Drawing.Size(78, 30);
            this.txtDigital_Input.TabIndex = 1;
            this.txtDigital_Input.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // frmDigitalInput
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(503, 212);
            this.Controls.Add(this.txtDigital_Input);
            this.Controls.Add(this.butLed);
            this.Name = "frmDigitalInput";
            this.Text = "קליטת אות דגיטלי מהארדואינו לצג המחשב";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button butLed;
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.TextBox txtDigital_Input;
    }
}

