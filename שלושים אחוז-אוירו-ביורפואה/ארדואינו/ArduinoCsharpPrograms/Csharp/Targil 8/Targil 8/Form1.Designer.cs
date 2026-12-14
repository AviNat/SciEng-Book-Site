namespace Targil_8
{
    partial class frmBlinking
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
            this.butBlinking = new System.Windows.Forms.Button();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.butStopBlinking = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.txtBlinkingTime = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // butBlinking
            // 
            this.butBlinking.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.butBlinking.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.butBlinking.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butBlinking.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.butBlinking.Location = new System.Drawing.Point(98, 70);
            this.butBlinking.Name = "butBlinking";
            this.butBlinking.Size = new System.Drawing.Size(213, 63);
            this.butBlinking.TabIndex = 3;
            this.butBlinking.Text = "הפעלת הבהוב";
            this.butBlinking.UseVisualStyleBackColor = false;
            this.butBlinking.Click += new System.EventHandler(this.butBlinking_Click);
            // 
            // butStopBlinking
            // 
            this.butStopBlinking.BackColor = System.Drawing.Color.Red;
            this.butStopBlinking.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.butStopBlinking.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butStopBlinking.ForeColor = System.Drawing.Color.White;
            this.butStopBlinking.Location = new System.Drawing.Point(98, 139);
            this.butStopBlinking.Name = "butStopBlinking";
            this.butStopBlinking.Size = new System.Drawing.Size(213, 63);
            this.butStopBlinking.TabIndex = 4;
            this.butStopBlinking.Text = "הפסקת הבהוב";
            this.butStopBlinking.UseVisualStyleBackColor = false;
            this.butStopBlinking.Click += new System.EventHandler(this.butStopBlinking_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(329, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 17);
            this.label1.TabIndex = 6;
            this.label1.Text = "קביעת קצב הבהוב בשניות";
            // 
            // txtBlinkingTime
            // 
            this.txtBlinkingTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBlinkingTime.Location = new System.Drawing.Point(367, 86);
            this.txtBlinkingTime.Name = "txtBlinkingTime";
            this.txtBlinkingTime.Size = new System.Drawing.Size(96, 30);
            this.txtBlinkingTime.TabIndex = 7;
            this.txtBlinkingTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // frmBlinking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(519, 259);
            this.Controls.Add(this.txtBlinkingTime);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.butStopBlinking);
            this.Controls.Add(this.butBlinking);
            this.Name = "frmBlinking";
            this.Text = "תרגיל 7-הבהוב לד";
            this.Load += new System.EventHandler(this.frmBlinking_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button butBlinking;
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.Button butStopBlinking;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtBlinkingTime;
    }
}

