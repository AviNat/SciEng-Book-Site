namespace WindowsFormsApplication1
{
    partial class frmMolecule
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
            this.butMolecule = new System.Windows.Forms.Button();
            this.txtMolecule = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // butMolecule
            // 
            this.butMolecule.Location = new System.Drawing.Point(53, 35);
            this.butMolecule.Name = "butMolecule";
            this.butMolecule.Size = new System.Drawing.Size(101, 23);
            this.butMolecule.TabIndex = 0;
            this.butMolecule.Text = "DNA קליטת קטע";
            this.butMolecule.UseVisualStyleBackColor = true;
            this.butMolecule.Click += new System.EventHandler(this.butMolecule_Click);
            // 
            // txtMolecule
            // 
            this.txtMolecule.Location = new System.Drawing.Point(175, 38);
            this.txtMolecule.Name = "txtMolecule";
            this.txtMolecule.Size = new System.Drawing.Size(130, 20);
            this.txtMolecule.TabIndex = 1;
            // 
            // frmMolecule
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(378, 88);
            this.Controls.Add(this.txtMolecule);
            this.Controls.Add(this.butMolecule);
            this.Name = "frmMolecule";
            this.Text = "שאלה 4 תחומי תשעב";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button butMolecule;
        private System.Windows.Forms.TextBox txtMolecule;
    }
}

