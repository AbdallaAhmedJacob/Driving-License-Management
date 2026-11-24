namespace DVLD.WinForms.Users
{
    partial class frmListUsers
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
            this.cmIsActive = new System.Windows.Forms.ComboBox();
            this.usrManageUsers = new DVLD.WinForms.Cntrols.usrManagementScreen();
            this.SuspendLayout();
            // 
            // cmIsActive
            // 
            this.cmIsActive.CausesValidation = false;
            this.cmIsActive.FormattingEnabled = true;
            this.cmIsActive.Location = new System.Drawing.Point(242, 133);
            this.cmIsActive.Name = "cmIsActive";
            this.cmIsActive.Size = new System.Drawing.Size(182, 28);
            this.cmIsActive.TabIndex = 1;
            // 
            // usrManageUsers
            // 
            this.usrManageUsers.DataSource = null;
            this.usrManageUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.usrManageUsers.IsSearchTextBoxVisible = true;
            this.usrManageUsers.Location = new System.Drawing.Point(10, 12);
            this.usrManageUsers.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.usrManageUsers.Name = "usrManageUsers";
            this.usrManageUsers.NumericFilterFields = null;
            this.usrManageUsers.Padding = new System.Windows.Forms.Padding(10, 15, 10, 15);
            this.usrManageUsers.ScreenTitle = "Manage Users";
            this.usrManageUsers.SearchText = "";
            this.usrManageUsers.SelectedFilterItem = null;
            this.usrManageUsers.Size = new System.Drawing.Size(780, 538);
            this.usrManageUsers.TabIndex = 0;
            this.usrManageUsers.Load += new System.EventHandler(this.usrManageUsers_Load);
            // 
            // frmListUsers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 562);
            this.Controls.Add(this.cmIsActive);
            this.Controls.Add(this.usrManageUsers);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "frmListUsers";
            this.Padding = new System.Windows.Forms.Padding(10, 12, 10, 12);
            this.Text = "frmListUsers";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ComboBox cmIsActive;
        private Cntrols.usrManagementScreen usrManageUsers;
    }
}