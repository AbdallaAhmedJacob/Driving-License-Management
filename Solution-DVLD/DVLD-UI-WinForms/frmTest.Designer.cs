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
            this.usrPersonWithFilter1 = new DVLD.WinForms.People.Controls.usrPersonWithFilter(usrPerson.SavedClick);
            this.SuspendLayout();
            // 
            // usrPersonWithFilter1
            // 
            this.usrPersonWithFilter1.Location = new System.Drawing.Point(71, 30);
            this.usrPersonWithFilter1.Name = "usrPersonWithFilter1";
            this.usrPersonWithFilter1.Size = new System.Drawing.Size(761, 536);
            this.usrPersonWithFilter1.TabIndex = 0;
            // 
            // frmTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(926, 638);
            this.Controls.Add(this.usrPersonWithFilter1);
            this.Name = "frmTest";
            this.Text = "frmTest";
            this.ResumeLayout(false);

        }

        #endregion

        private People.Controls.usrPersonWithFilter usrPersonWithFilter1;
    }
}