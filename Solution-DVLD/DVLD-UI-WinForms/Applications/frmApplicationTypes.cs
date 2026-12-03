using DVLD.Business.Applications;
using DVLD.Business.Users;
using DVLD.WinForms.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.WinForms.Applications
{
    public partial class frmApplicationTypes : frmBase
    {
        DataTable _dtApplicationTypes = clsApplicationTypes.GetAllApplicationTypes();

        public frmApplicationTypes()
        {
            InitializeComponent();
        }

        private void usrManagementScreen_Load(object sender, EventArgs e)
        {
            usrManagementScreen.IsPanalToolParVisible = false;
            usrManagementScreen.DataSource = _dtApplicationTypes;
            usrManagementScreen.RecordsCount = _dtApplicationTypes.Rows.Count;

            PopulateContextMenuStrip();
        }

        private void Edit_Click(object sender, EventArgs e)
        {

        }

        private void PopulateContextMenuStrip()
        {
            ContextMenuStrip Menu = new ContextMenuStrip();
            Menu.Items.Add("Edit", null, Edit_Click);
            
            usrManagementScreen.GridContextMenu = Menu;
        }
        }
    }
