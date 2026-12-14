namespace שליטה_בפין_13
{
    partial class frmControlPin13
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
            this.butLed13OnOff = new System.Windows.Forms.Button();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.SuspendLayout();
            // 
            // butLed13OnOff
            // 
            this.butLed13OnOff.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butLed13OnOff.Location = new System.Drawing.Point(127, 94);
            this.butLed13OnOff.Name = "butLed13OnOff";
            this.butLed13OnOff.Size = new System.Drawing.Size(290, 54);
            this.butLed13OnOff.TabIndex = 0;
            this.butLed13OnOff.Text = "הדלקה/כיבוי לד בין 13";
            this.butLed13OnOff.UseVisualStyleBackColor = true;
            this.butLed13OnOff.Click += new System.EventHandler(this.butLed13OnOff_Click);
            // 
            // frmControlPin13
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(549, 244);
            this.Controls.Add(this.butLed13OnOff);
            this.Name = "frmControlPin13";
            this.Text = "קשור בין סי שארפ לארדואינו";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button butLed13OnOff;
        private System.IO.Ports.SerialPort serialPort1;
    }
}

