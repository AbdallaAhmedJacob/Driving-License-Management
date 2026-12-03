namespace DVLD.WinForms.Applications
{
    partial class frmApplicationTypes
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
            this.usrManagementScreen = new DVLD.WinForms.Cntrols.usrManagementScreen();
            this.SuspendLayout();
            // 
            // usrManagementScreen
            // 
            this.usrManagementScreen.DataSource = null;
            this.usrManagementScreen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.usrManagementScreen.IsSearchTextBoxVisible = true;
            this.usrManagementScreen.Location = new System.Drawing.Point(10, 10);
            this.usrManagementScreen.Name = "usrManagementScreen";
            this.usrManagementScreen.NumericFilterFields = null;
            this.usrManagementScreen.Padding = new System.Windows.Forms.Padding(10);
            this.usrManagementScreen.ScreenTitle = "Manage Application Types";
            this.usrManagementScreen.SearchText = "";
            this.usrManagementScreen.SelectedFilterItem = null;
            this.usrManagementScreen.Size = new System.Drawing.Size(937, 583);
            this.usrManagementScreen.TabIndex = 0;
            this.usrManagementScreen.Load += new System.EventHandler(this.usrManagementScreen_Load);
            // 
            // frmApplicationTypes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(957, 603);
            this.Controls.Add(this.usrManagementScreen);
            this.Name = "frmApplicationTypes";
            this.Text = "Application Types";
            this.ResumeLayout(false);

        }

        #endregion

        private Cntrols.usrManagementScreen usrManagementScreen;
    }
}