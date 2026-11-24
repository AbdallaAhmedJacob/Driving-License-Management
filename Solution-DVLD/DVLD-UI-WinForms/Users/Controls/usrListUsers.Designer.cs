namespace DVLD.WinForms.Users.Controls
{
    partial class usrListUsers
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

        #region Component Designer generated code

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
            this.cmIsActive.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmIsActive.FormattingEnabled = true;
            this.cmIsActive.Location = new System.Drawing.Point(243, 110);
            this.cmIsActive.Name = "cmIsActive";
            this.cmIsActive.Size = new System.Drawing.Size(182, 24);
            this.cmIsActive.TabIndex = 2;
            this.cmIsActive.Visible = false;
            this.cmIsActive.SelectedIndexChanged += new System.EventHandler(this.cmIsActive_SelectedIndexChanged);
            // 
            // usrManageUsers
            // 
            this.usrManageUsers.DataSource = null;
            this.usrManageUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.usrManageUsers.IsSearchTextBoxVisible = true;
            this.usrManageUsers.Location = new System.Drawing.Point(10, 10);
            this.usrManageUsers.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.usrManageUsers.Name = "usrManageUsers";
            this.usrManageUsers.NumericFilterFields = null;
            this.usrManageUsers.Padding = new System.Windows.Forms.Padding(10, 15, 10, 15);
            this.usrManageUsers.ScreenTitle = "Manage Users";
            this.usrManageUsers.SearchText = "";
            this.usrManageUsers.SelectedFilterItem = null;
            this.usrManageUsers.Size = new System.Drawing.Size(780, 542);
            this.usrManageUsers.TabIndex = 1;
            this.usrManageUsers.Load += new System.EventHandler(this.usrManageUsers_Load);
            // 
            // usrListUsers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.cmIsActive);
            this.Controls.Add(this.usrManageUsers);
            this.Name = "usrListUsers";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(800, 562);
            this.ResumeLayout(false);

        }

        #endregion

        private Cntrols.usrManagementScreen usrManageUsers;
        private System.Windows.Forms.ComboBox cmIsActive;
    }
}
