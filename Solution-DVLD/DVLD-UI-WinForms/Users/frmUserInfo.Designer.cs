namespace DVLD.WinForms.Users
{
    partial class frmUserInfo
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
            this.usrPersonCard1 = new DVLD.WinForms.Cntrols.People.usrPersonCard();
            this.usrLogininfo1 = new DVLD.WinForms.Users.Controls.usrLogininfo();
            this.SuspendLayout();
            // 
            // usrPersonCard1
            // 
            this.usrPersonCard1.Location = new System.Drawing.Point(12, 12);
            this.usrPersonCard1.Name = "usrPersonCard1";
            this.usrPersonCard1.Padding = new System.Windows.Forms.Padding(10);
            this.usrPersonCard1.Size = new System.Drawing.Size(750, 443);
            this.usrPersonCard1.TabIndex = 0;
            // 
            // usrLogininfo1
            // 
            this.usrLogininfo1.Location = new System.Drawing.Point(12, 451);
            this.usrLogininfo1.Name = "usrLogininfo1";
            this.usrLogininfo1.Padding = new System.Windows.Forms.Padding(10);
            this.usrLogininfo1.Size = new System.Drawing.Size(750, 73);
            this.usrLogininfo1.TabIndex = 1;
            this.usrLogininfo1.User = null;
            // 
            // frmUserInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(761, 532);
            this.Controls.Add(this.usrLogininfo1);
            this.Controls.Add(this.usrPersonCard1);
            this.Name = "frmUserInfo";
            this.Text = "User Info";
            this.ResumeLayout(false);

        }

        #endregion

        private Cntrols.People.usrPersonCard usrPersonCard1;
        private Controls.usrLogininfo usrLogininfo1;
    }
}