namespace DVLD.WinForms
{
    partial class frmTest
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
            this.usrPersonWithFilter2 = new DVLD.WinForms.People.Controls.usrPersonWithFilter();
            this.SuspendLayout();
            // 
            // usrPersonWithFilter2
            // 
            this.usrPersonWithFilter2.Location = new System.Drawing.Point(46, 32);
            this.usrPersonWithFilter2.Name = "usrPersonWithFilter2";
            this.usrPersonWithFilter2.Size = new System.Drawing.Size(761, 536);
            this.usrPersonWithFilter2.TabIndex = 0;
            // 
            // frmTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(926, 638);
            this.Controls.Add(this.usrPersonWithFilter2);
            this.Name = "frmTest";
            this.Text = "frmTest";
            this.ResumeLayout(false);

        }

        #endregion

        private People.Controls.usrPersonWithFilter usrPersonWithFilter1;
        private People.Controls.usrPersonWithFilter usrPersonWithFilter2;
    }
}