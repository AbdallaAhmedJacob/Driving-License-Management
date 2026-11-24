using DVLD.WinForms.UI;

namespace DVLD.WinForms.People.Controls
{
    partial class usrListPeople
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
            this.pnlGenderFilter = new System.Windows.Forms.Panel();
            this.rdFemale = new System.Windows.Forms.RadioButton();
            this.rdMale = new System.Windows.Forms.RadioButton();
            this.dtpDateFilter = new System.Windows.Forms.DateTimePicker();
            this.pnlToolbar.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.pnlGenderFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // usrHeaderManagementScreen
            // 
            this.usrHeaderManagementScreen.Title = "Manage People";
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.Controls.Add(this.pnlGenderFilter);
            this.pnlToolbar.Controls.Add(this.dtpDateFilter);
            this.pnlToolbar.Controls.SetChildIndex(this.btnAddNew, 0);
            this.pnlToolbar.Controls.SetChildIndex(this.lblFilterBy, 0);
            this.pnlToolbar.Controls.SetChildIndex(this.cbFilterBy, 0);
            this.pnlToolbar.Controls.SetChildIndex(this.dtpDateFilter, 0);
            this.pnlToolbar.Controls.SetChildIndex(this.txtSearch, 0);
            this.pnlToolbar.Controls.SetChildIndex(this.pnlGenderFilter, 0);
            // 
            // cbFilterBy
            // 
            this.cbFilterBy.Location = new System.Drawing.Point(79, 10);
            // 
            // lblFilterBy
            // 
            this.lblFilterBy.Location = new System.Drawing.Point(14, 13);
            // 
            // btnAddNew
            // 
            this.btnAddNew.FlatAppearance.BorderSize = 0;
            this.btnAddNew.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnAddNew.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(222, 12);
            this.txtSearch.TextChanged += new System.EventHandler(this.usrManagePeople_SearchTextChanged);
            this.txtSearch.Enter += new System.EventHandler(this.usrManagePeople_SearchTextChanged);
            // 
            // pnlGenderFilter
            // 
            this.pnlGenderFilter.Controls.Add(this.rdFemale);
            this.pnlGenderFilter.Controls.Add(this.rdMale);
            this.pnlGenderFilter.Location = new System.Drawing.Point(222, 12);
            this.pnlGenderFilter.MaximumSize = new System.Drawing.Size(183, 29);
            this.pnlGenderFilter.Name = "pnlGenderFilter";
            this.pnlGenderFilter.Size = new System.Drawing.Size(183, 29);
            this.pnlGenderFilter.TabIndex = 5;
            // 
            // rdFemale
            // 
            this.rdFemale.Location = new System.Drawing.Point(103, 4);
            this.rdFemale.Name = "rdFemale";
            this.rdFemale.Size = new System.Drawing.Size(74, 20);
            this.rdFemale.TabIndex = 1;
            this.rdFemale.TabStop = true;
            this.rdFemale.Text = "Female";
            this.rdFemale.UseVisualStyleBackColor = true;
            this.rdFemale.CheckedChanged += new System.EventHandler(this.rdMale_CheckedChanged);
            // 
            // rdMale
            // 
            this.rdMale.Location = new System.Drawing.Point(4, 4);
            this.rdMale.Name = "rdMale";
            this.rdMale.Size = new System.Drawing.Size(58, 20);
            this.rdMale.TabIndex = 0;
            this.rdMale.TabStop = true;
            this.rdMale.Text = "Male";
            this.rdMale.UseVisualStyleBackColor = true;
            this.rdMale.CheckedChanged += new System.EventHandler(this.rdMale_CheckedChanged);
            // 
            // dtpDateFilter
            // 
            this.dtpDateFilter.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFilter.Location = new System.Drawing.Point(222, 13);
            this.dtpDateFilter.MaximumSize = new System.Drawing.Size(183, 22);
            this.dtpDateFilter.MinimumSize = new System.Drawing.Size(183, 22);
            this.dtpDateFilter.Name = "dtpDateFilter";
            this.dtpDateFilter.Size = new System.Drawing.Size(183, 22);
            this.dtpDateFilter.TabIndex = 6;
            this.dtpDateFilter.ValueChanged += new System.EventHandler(this.dtpDateFilter_ValueChanged);
            this.dtpDateFilter.VisibleChanged += new System.EventHandler(this.dtpDateFilter_ValueChanged);
            // 
            // usrListPeople
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Name = "usrListPeople";
            this.ScreenTitle = "Manage People";
            this.Load += new System.EventHandler(this.usrPeopleList_Load);
            this.Controls.SetChildIndex(this.usrHeaderManagementScreen, 0);
            this.Controls.SetChildIndex(this.pnlToolbar, 0);
            this.Controls.SetChildIndex(this.pnlFooter, 0);
            this.Controls.SetChildIndex(this.pnlGridContainer, 0);
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.pnlGenderFilter.ResumeLayout(false);
            this.ResumeLayout(false);


        }

        #endregion

        private System.Windows.Forms.Panel pnlGenderFilter;
        private System.Windows.Forms.RadioButton rdFemale;
        private System.Windows.Forms.RadioButton rdMale;
        private System.Windows.Forms.DateTimePicker dtpDateFilter;
    }
}
