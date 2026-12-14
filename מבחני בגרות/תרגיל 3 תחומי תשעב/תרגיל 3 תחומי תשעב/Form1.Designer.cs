namespace WindowsFormsApplication1
{
    partial class frmTargil3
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
            this.butTicket = new System.Windows.Forms.Button();
            this.txtTicket = new System.Windows.Forms.TextBox();
            this.txtG = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // butTicket
            // 
            this.butTicket.Location = new System.Drawing.Point(73, 80);
            this.butTicket.Name = "butTicket";
            this.butTicket.Size = new System.Drawing.Size(126, 30);
            this.butTicket.TabIndex = 0;
            this.butTicket.Text = "קליטת כרטיס";
            this.butTicket.UseVisualStyleBackColor = true;
            this.butTicket.Click += new System.EventHandler(this.butTicket_Click);
            // 
            // txtTicket
            // 
            this.txtTicket.Location = new System.Drawing.Point(219, 90);
            this.txtTicket.Name = "txtTicket";
            this.txtTicket.Size = new System.Drawing.Size(156, 20);
            this.txtTicket.TabIndex = 1;
            // 
            // txtG
            // 
            this.txtG.Location = new System.Drawing.Point(219, 116);
            this.txtG.Name = "txtG";
            this.txtG.Size = new System.Drawing.Size(43, 20);
            this.txtG.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(268, 119);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "שער כניסה";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(381, 97);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "קוד כרטיס";
            // 
            // frmTargil3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 170);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtG);
            this.Controls.Add(this.txtTicket);
            this.Controls.Add(this.butTicket);
            this.Name = "frmTargil3";
            this.Text = "שאלה 3 מדעי ההנדס א תשעב";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button butTicket;
        private System.Windows.Forms.TextBox txtTicket;
        private System.Windows.Forms.TextBox txtG;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

